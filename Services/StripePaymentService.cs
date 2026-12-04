using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;
using WebsiteBanXe.Data;
using WebsiteBanXe.Models;

namespace WebsiteBanXe.Services
{
    public class StripeKeysConfig
    {
        public string PublishableKey { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
        public string WebhookSecret { get; set; } = string.Empty;
        public bool IsLiveApiConfigured { get; set; }
    }

    public class StripeSessionResult
    {
        public bool Success { get; set; }
        public string? CheckoutUrl { get; set; }
        public string? SessionId { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class StripePaymentService
    {
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;

        private const string DemoPubKey = "DEMO_STRIPE_PUBLISHABLE_KEY";
        private const string DemoSecretKey = "DEMO_STRIPE_SECRET_KEY";

        public StripePaymentService(ApplicationDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<StripeKeysConfig> GetStripeConfigAsync()
        {
            var dbSettings = await _db.SiteSettings
                .Where(s => s.SettingGroup == "Stripe")
                .ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue);

            string dbPub = dbSettings.GetValueOrDefault("StripePublishableKey", "")?.Trim() ?? "";
            string dbSec = dbSettings.GetValueOrDefault("StripeSecretKey", "")?.Trim() ?? "";
            string dbWh = dbSettings.GetValueOrDefault("StripeWebhookSecret", "")?.Trim() ?? "";

            string cfgPub = _config["Stripe:PublishableKey"]?.Trim() ?? "";
            string cfgSec = _config["Stripe:SecretKey"]?.Trim() ?? "";
            string cfgWh = _config["Stripe:WebhookSecret"]?.Trim() ?? "";

            // Ưu tiên khóa thật (không phải khóa demo mặc định) từ DB hoặc appsettings.json
            string finalPub = IsRealPublishableKey(dbPub)
                ? dbPub
                : (IsRealPublishableKey(cfgPub) ? cfgPub : (string.IsNullOrEmpty(dbPub) ? DemoPubKey : dbPub));

            string finalSec = IsRealSecretKey(dbSec)
                ? dbSec
                : (IsRealSecretKey(dbWh) ? dbWh : (IsRealSecretKey(cfgSec) ? cfgSec : (string.IsNullOrEmpty(dbSec) ? DemoSecretKey : dbSec)));

            string finalWh = !string.IsNullOrEmpty(dbWh) ? dbWh : cfgWh;

            return new StripeKeysConfig
            {
                PublishableKey = finalPub,
                SecretKey = finalSec,
                WebhookSecret = finalWh,
                IsLiveApiConfigured = IsRealSecretKey(finalSec)
            };
        }

        public static bool IsRealSecretKey(string? key)
        {
            if (string.IsNullOrWhiteSpace(key)) return false;
            string k = key.Trim();
            if (k.Equals(DemoSecretKey, StringComparison.OrdinalIgnoreCase)) return false;
            return (k.StartsWith("sk_test_", StringComparison.OrdinalIgnoreCase) ||
                    k.StartsWith("sk_live_", StringComparison.OrdinalIgnoreCase) ||
                    k.StartsWith("rk_test_", StringComparison.OrdinalIgnoreCase) ||
                    k.StartsWith("rk_live_", StringComparison.OrdinalIgnoreCase)) && k.Length > 30;
        }

        public static bool IsRealPublishableKey(string? key)
        {
            if (string.IsNullOrWhiteSpace(key)) return false;
            string k = key.Trim();
            if (k.Equals(DemoPubKey, StringComparison.OrdinalIgnoreCase)) return false;
            return (k.StartsWith("pk_test_", StringComparison.OrdinalIgnoreCase) ||
                    k.StartsWith("pk_live_", StringComparison.OrdinalIgnoreCase)) && k.Length > 30;
        }

        public async Task SaveStripeKeysAsync(string publishableKey, string secretKey, string? webhookSecret)
        {
            await UpsertSettingAsync("StripePublishableKey", publishableKey.Trim(), "Stripe", "Stripe Publishable Key (pk_test_... / pk_live_...)");
            await UpsertSettingAsync("StripeSecretKey", secretKey.Trim(), "Stripe", "Stripe Secret Key (sk_test_... / sk_live_...)");
            if (!string.IsNullOrWhiteSpace(webhookSecret))
            {
                await UpsertSettingAsync("StripeWebhookSecret", webhookSecret.Trim(), "Stripe", "Stripe Webhook Endpoint Secret (whsec_...)");
            }
            await _db.SaveChangesAsync();
        }

        private async Task UpsertSettingAsync(string key, string value, string group, string desc)
        {
            var existing = await _db.SiteSettings.FirstOrDefaultAsync(s => s.SettingKey == key);
            if (existing != null)
            {
                existing.SettingValue = value;
                existing.UpdatedAt = DateTime.Now;
            }
            else
            {
                _db.SiteSettings.Add(new SiteSetting
                {
                    SettingKey = key,
                    SettingValue = value,
                    SettingGroup = group,
                    Description = desc,
                    UpdatedAt = DateTime.Now
                });
            }
        }

        public async Task<StripeSessionResult> CreateHostedCheckoutSessionAsync(CarOrder order, Car car, string baseUrl)
        {
            var cfg = await GetStripeConfigAsync();
            if (!cfg.IsLiveApiConfigured)
            {
                return new StripeSessionResult
                {
                    Success = false,
                    ErrorMessage = "Chưa cấu hình Stripe Secret Key thật (sk_test_...). Bạn có thể nhập khóa API Stripe hoặc thanh toán qua Cổng Sandbox tích hợp sẵn."
                };
            }

            try
            {
                StripeConfiguration.ApiKey = cfg.SecretKey;

                // Lưu ý: Giới hạn giao dịch tối đa của Stripe đối với VND là 99,999,999 VND
                long vndAmount = Math.Clamp((long)Math.Round(order.DepositAmount, 0), 50000L, 99999999L);

                var images = new List<string>();
                if (!string.IsNullOrWhiteSpace(car.ThumbnailUrl) &&
                    (car.ThumbnailUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                     car.ThumbnailUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
                {
                    images.Add(car.ThumbnailUrl);
                }

                var options = new SessionCreateOptions
                {
                    Mode = "payment",
                    CustomerEmail = order.CustomerEmail,
                    ClientReferenceId = order.OrderCode,
                    Metadata = new Dictionary<string, string>
                    {
                        ["OrderCode"] = order.OrderCode,
                        ["CustomerName"] = order.CustomerName,
                        ["CustomerPhone"] = order.CustomerPhone,
                        ["CarName"] = car.Name,
                        ["SelectedColor"] = order.SelectedColor,
                        ["InteriorColor"] = order.InteriorColor
                    },
                    LineItems = new List<SessionLineItemOptions>
                    {
                        new SessionLineItemOptions
                        {
                            Quantity = 1,
                            PriceData = new SessionLineItemPriceDataOptions
                            {
                                Currency = "vnd",
                                UnitAmount = vndAmount,
                                ProductData = new SessionLineItemPriceDataProductDataOptions
                                {
                                    Name = $"Đặt cọc giữ xe ô tô: {car.Name}",
                                    Description = $"Mã đơn: {order.OrderCode} | Ngoại thất: {order.SelectedColor} | Nội thất: {order.InteriorColor} | ĐK biển: {order.RegistrationProvince}",
                                    Images = images.Any() ? images : null
                                }
                            }
                        }
                    },
                    SuccessUrl = $"{baseUrl.TrimEnd('/')}/Orders/StripeCallback?orderCode={Uri.EscapeDataString(order.OrderCode)}&session_id={{CHECKOUT_SESSION_ID}}",
                    CancelUrl = $"{baseUrl.TrimEnd('/')}/Orders/StripeCheckout?orderCode={Uri.EscapeDataString(order.OrderCode)}&cancelled=true"
                };

                var service = new SessionService();
                Session session = await service.CreateAsync(options);

                order.StripeSessionId = session.Id;
                await _db.SaveChangesAsync();

                return new StripeSessionResult
                {
                    Success = true,
                    CheckoutUrl = session.Url,
                    SessionId = session.Id
                };
            }
            catch (StripeException ex)
            {
                return new StripeSessionResult
                {
                    Success = false,
                    ErrorMessage = $"Lỗi kết nối Stripe API: {ex.StripeError?.Message ?? ex.Message}"
                };
            }
            catch (Exception ex)
            {
                return new StripeSessionResult
                {
                    Success = false,
                    ErrorMessage = $"Không thể khởi tạo phiên Stripe Checkout: {ex.Message}"
                };
            }
        }

        public async Task<(bool IsPaid, string? PaymentIntentId, string? SessionId)> VerifySessionAsync(string sessionId)
        {
            var cfg = await GetStripeConfigAsync();
            if (!cfg.IsLiveApiConfigured || string.IsNullOrWhiteSpace(sessionId))
            {
                return (false, null, sessionId);
            }

            try
            {
                StripeConfiguration.ApiKey = cfg.SecretKey;
                var service = new SessionService();
                var session = await service.GetAsync(sessionId);

                bool isPaid = string.Equals(session.PaymentStatus, "paid", StringComparison.OrdinalIgnoreCase);
                return (isPaid, session.PaymentIntentId, session.Id);
            }
            catch
            {
                return (false, null, sessionId);
            }
        }
    }
}
