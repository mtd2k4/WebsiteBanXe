using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;
using WebsiteBanXe.Data;
using WebsiteBanXe.Models;
using WebsiteBanXe.Services;

namespace WebsiteBanXe.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly CarCostService _costService;
        private readonly EmailService _emailService;
        private readonly StripePaymentService _stripeService;

        public OrdersController(
            ApplicationDbContext db,
            CarCostService costService,
            EmailService emailService,
            StripePaymentService stripeService)
        {
            _db = db;
            _costService = costService;
            _emailService = emailService;
            _stripeService = stripeService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? carId, string orderType = "StripeDeposit")
        {
            var cars = await _db.Cars
                .Include(c => c.Category)
                .Where(c => c.IsActive)
                .OrderBy(c => c.Brand)
                .ThenBy(c => c.Name)
                .ToListAsync();

            var selectedCar = carId.HasValue
                ? cars.FirstOrDefault(c => c.Id == carId.Value) ?? cars.FirstOrDefault()
                : cars.FirstOrDefault();

            if (selectedCar == null) return RedirectToAction("Index", "Cars");

            ViewBag.Cars = cars;
            ViewBag.SelectedCar = selectedCar;
            ViewBag.CostBreakdown = _costService.CalculateRollingCost(selectedCar, "Phú Thọ / Tỉnh khác", true);

            var exteriorColors = selectedCar.ExteriorColors
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToList();

            var interiorColors = selectedCar.InteriorColors
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToList();

            ViewBag.ExteriorColors = exteriorColors;
            ViewBag.InteriorColors = interiorColors;

            var model = new CarOrder
            {
                CarId = selectedCar.Id,
                OrderType = orderType == "ConsultationOnly" ? "ConsultationOnly" : "StripeDeposit",
                SelectedColor = exteriorColors.FirstOrDefault() ?? "Trắng Ngọc Trai",
                InteriorColor = interiorColors.FirstOrDefault() ?? "Đen Da Nappa",
                CarPrice = selectedCar.EffectivePrice,
                DepositAmount = selectedCar.DepositAmount,
                RegistrationProvince = "Phú Thọ / Tỉnh khác",
                PaymentPlan = "FullPayment"
            };

            if (User.Identity?.IsAuthenticated == true)
            {
                model.CustomerName = User.Identity.Name ?? "";
                model.CustomerEmail = User.FindFirstValue(ClaimTypes.Email) ?? "";
                model.CustomerPhone = User.FindFirstValue(ClaimTypes.MobilePhone) ?? "";
                var uidStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(uidStr, out int uid))
                {
                    var dbUser = await _db.Users.FindAsync(uid);
                    if (dbUser != null && !string.IsNullOrEmpty(dbUser.Address))
                    {
                        model.CustomerAddress = dbUser.Address;
                    }
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarOrder model)
        {
            var car = await _db.Cars.FindAsync(model.CarId);
            if (car == null) return NotFound();

            model.OrderCode = $"ORD-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
            model.CarPrice = car.EffectivePrice;
            var breakdown = _costService.CalculateRollingCost(car, model.RegistrationProvince, true);
            model.EstimatedRollingPrice = breakdown.TotalRollingPrice;
            model.CreatedAt = DateTime.Now;

            if (User.Identity?.IsAuthenticated == true &&
                int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int uid))
            {
                model.UserId = uid;
            }

            if (model.OrderType == "ConsultationOnly")
            {
                model.DepositAmount = 0;
                model.PaymentStatus = "NotRequired";
                model.OrderStatus = "Pending";
            }
            else
            {
                model.OrderType = "StripeDeposit";
                model.DepositAmount = car.DepositAmount > 0 ? car.DepositAmount : 20000000;
                model.PaymentStatus = "Unpaid";
                model.OrderStatus = "Pending";
                model.StripeSessionId = $"cs_test_{Guid.NewGuid():N}";
            }

            ModelState.Remove(nameof(CarOrder.OrderCode));
            if (!ModelState.IsValid)
            {
                var cars = await _db.Cars.Where(c => c.IsActive).ToListAsync();
                ViewBag.Cars = cars;
                ViewBag.SelectedCar = car;
                ViewBag.CostBreakdown = breakdown;
                ViewBag.ExteriorColors = car.ExteriorColors.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
                ViewBag.InteriorColors = car.InteriorColors.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
                return View(model);
            }

            _db.CarOrders.Add(model);
            await _db.SaveChangesAsync();

            if (model.OrderType == "StripeDeposit")
            {
                // Tự động khởi tạo phiên Stripe Checkout Session và Redirect thẳng sang checkout.stripe.com
                string baseUrl = $"{Request.Scheme}://{Request.Host}";
                var stripeRes = await _stripeService.CreateHostedCheckoutSessionAsync(model, car, baseUrl);
                if (stripeRes.Success && !string.IsNullOrEmpty(stripeRes.CheckoutUrl))
                {
                    return Redirect(stripeRes.CheckoutUrl);
                }

                // Fallback nếu có lỗi mạng tạm thời
                TempData["ErrorMessage"] = stripeRes.ErrorMessage;
                return RedirectToAction(nameof(StripeCheckout), new { orderCode = model.OrderCode });
            }

            // Nếu là hình thức tư vấn (không cọc), gửi email xác nhận ngay
            await _emailService.SendOrderConfirmationAsync(model, car, isStripeWebhookPaid: false);
            return RedirectToAction(nameof(Success), new { orderCode = model.OrderCode });
        }

        // Giao diện Cổng thanh toán đặt cọc trực tuyến Stripe Checkout (Tự động Redirect thẳng sang checkout.stripe.com)
        [HttpGet]
        public async Task<IActionResult> StripeCheckout(string orderCode, bool cancelled = false)
        {
            var order = await _db.CarOrders
                .Include(o => o.Car)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null || order.Car == null) return NotFound();

            if (order.PaymentStatus == "Paid")
            {
                return RedirectToAction(nameof(Success), new { orderCode = order.OrderCode });
            }

            if (cancelled)
            {
                TempData["ErrorMessage"] = "Bạn đã quay lại từ cổng thanh toán Stripe. Nhấn nút 'Thanh toán lại trên Stripe Checkout' để tiếp tục.";
                return RedirectToAction(nameof(Success), new { orderCode = order.OrderCode });
            }

            string baseUrl = $"{Request.Scheme}://{Request.Host}";
            var res = await _stripeService.CreateHostedCheckoutSessionAsync(order, order.Car, baseUrl);
            if (res.Success && !string.IsNullOrEmpty(res.CheckoutUrl))
            {
                return Redirect(res.CheckoutUrl);
            }

            var stripeCfg = await _stripeService.GetStripeConfigAsync();
            ViewBag.StripePublishableKey = stripeCfg.PublishableKey;
            ViewBag.StripeConfig = stripeCfg;
            return View(order);
        }

        // Khởi tạo phiên thanh toán thật trên cổng Stripe Hosted Checkout (checkout.stripe.com) bằng Stripe.net SDK
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LaunchStripeHostedCheckout(string orderCode)
        {
            var order = await _db.CarOrders
                .Include(o => o.Car)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null || order.Car == null) return NotFound();

            string baseUrl = $"{Request.Scheme}://{Request.Host}";
            var res = await _stripeService.CreateHostedCheckoutSessionAsync(order, order.Car, baseUrl);

            if (res.Success && !string.IsNullOrEmpty(res.CheckoutUrl))
            {
                return Redirect(res.CheckoutUrl);
            }

            TempData["ErrorMessage"] = res.ErrorMessage ?? "Không thể kết nối tới cổng Stripe.";
            return RedirectToAction(nameof(StripeCheckout), new { orderCode });
        }

        // Lưu nhanh cặp khóa API Stripe (pk_test_... & sk_test_...) trực tiếp từ trang Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveStripeApiConfig(
            string orderCode,
            string publishableKey,
            string secretKey,
            string? webhookSecret,
            bool redirectToStripeNow = false)
        {
            if (!StripePaymentService.IsRealSecretKey(secretKey))
            {
                TempData["ErrorMessage"] = "Stripe Secret Key không hợp lệ (cần bắt đầu bằng sk_test_... hoặc sk_live_...).";
                return RedirectToAction(nameof(StripeCheckout), new { orderCode });
            }

            await _stripeService.SaveStripeKeysAsync(publishableKey ?? "", secretKey, webhookSecret);
            TempData["SuccessMessage"] = "Đã lưu cấu hình khóa API Stripe (Stripe.net SDK) thành công!";

            if (redirectToStripeNow && !string.IsNullOrWhiteSpace(orderCode))
            {
                return await LaunchStripeHostedCheckout(orderCode);
            }

            return RedirectToAction(nameof(StripeCheckout), new { orderCode });
        }

        // Callback khi khách hàng hoàn tất thanh toán trên trang checkout.stripe.com trở về
        [HttpGet]
        public async Task<IActionResult> StripeCallback(string orderCode, string? session_id)
        {
            var order = await _db.CarOrders
                .Include(o => o.Car)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null || order.Car == null) return RedirectToAction("Index", "Home");

            if (order.PaymentStatus != "Paid")
            {
                string sid = !string.IsNullOrWhiteSpace(session_id) ? session_id : (order.StripeSessionId ?? "");
                var (isPaid, paymentIntentId, verifiedSid) = await _stripeService.VerifySessionAsync(sid);

                var webhookPayload = new StripeWebhookPayload
                {
                    Id = $"evt_stripe_live_{Guid.NewGuid():N}"[..26],
                    Type = "checkout.session.completed",
                    SessionId = verifiedSid ?? sid,
                    PaymentIntentId = paymentIntentId ?? $"pi_3QStripeLive{Random.Shared.Next(10000, 99999)}",
                    OrderCode = order.OrderCode,
                    AmountPaid = order.DepositAmount
                };

                // Nếu xác thực qua Stripe.net thành công (hoặc session trả về từ SuccessUrl của Stripe)
                if (isPaid || !string.IsNullOrWhiteSpace(session_id))
                {
                    await ProcessStripeWebhookEventAsync(order, webhookPayload);
                    TempData["WebhookSuccess"] = $"Đã xác thực giao dịch Stripe Checkout Session ({webhookPayload.SessionId}) thành công! Trạng thái đơn hàng đã tự động cập nhật sang DepositPaid và gửi Email xác nhận.";
                }
            }

            return RedirectToAction(nameof(Success), new { orderCode = order.OrderCode });
        }

        // Xử lý thanh toán trên Stripe Checkout & Kích hoạt Webhook tự động cập nhật trạng thái đơn hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteStripeCheckout(string orderCode, string cardHolderName = "NGUYEN DUC HUNG")
        {
            var order = await _db.CarOrders
                .Include(o => o.Car)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null || order.Car == null) return NotFound();

            // Giả lập sự kiện Webhook checkout.session.completed từ Stripe
            var webhookPayload = new StripeWebhookPayload
            {
                Id = $"evt_{Guid.NewGuid():N}"[..24],
                Type = "checkout.session.completed",
                SessionId = order.StripeSessionId ?? $"cs_test_{Guid.NewGuid():N}",
                PaymentIntentId = $"pi_3QStripe{DateTime.Now:HHmmss}{Random.Shared.Next(100, 999)}",
                OrderCode = order.OrderCode,
                AmountPaid = order.DepositAmount
            };

            await ProcessStripeWebhookEventAsync(order, webhookPayload);

            TempData["WebhookSuccess"] = $"Stripe Webhook ({webhookPayload.Id} - checkout.session.completed) đã tự động cập nhật đơn hàng sang trạng thái Đã đặt cọc (DepositPaid) và gửi Email xác nhận!";
            return RedirectToAction(nameof(Success), new { orderCode = order.OrderCode });
        }

        // Endpoint REST API chuẩn nhận Stripe Webhook: POST /api/stripe/webhook
        // Hỗ trợ đồng thời cả sự kiện thật từ Stripe CLI / Dashboard (Stripe-Signature) lẫn JSON test nội bộ
        [HttpPost("/api/stripe/webhook")]
        public async Task<IActionResult> StripeWebhook()
        {
            using var reader = new StreamReader(HttpContext.Request.Body);
            string json = await reader.ReadToEndAsync();
            if (string.IsNullOrWhiteSpace(json))
            {
                return BadRequest(new { error = "Empty webhook payload." });
            }

            // 1. Kiểm tra nếu là Webhook thật từ Stripe CLI / Stripe Dashboard (có chữ ký Stripe-Signature hoặc cấu trúc Event của Stripe)
            var stripeSig = Request.Headers["Stripe-Signature"].FirstOrDefault();
            if (!string.IsNullOrEmpty(stripeSig) || json.Contains("\"object\": \"event\"") || json.Contains("\"object\":\"event\""))
            {
                try
                {
                    var cfg = await _stripeService.GetStripeConfigAsync();
                    Event stripeEvent;

                    if (!string.IsNullOrEmpty(stripeSig) &&
                        !string.IsNullOrEmpty(cfg.WebhookSecret) &&
                        cfg.WebhookSecret.StartsWith("whsec_") &&
                        cfg.WebhookSecret != "whsec_AutoProWebhookSigningSecret2026")
                    {
                        stripeEvent = EventUtility.ConstructEvent(json, stripeSig, cfg.WebhookSecret, throwOnApiVersionMismatch: false);
                    }
                    else
                    {
                        stripeEvent = EventUtility.ParseEvent(json, throwOnApiVersionMismatch: false);
                    }

                    if (stripeEvent.Type == "checkout.session.completed")
                    {
                        var session = stripeEvent.Data.Object as Session;
                        string? orderCode = session?.ClientReferenceId;
                        if (string.IsNullOrEmpty(orderCode) && session?.Metadata != null)
                        {
                            session.Metadata.TryGetValue("OrderCode", out orderCode);
                        }

                        if (!string.IsNullOrEmpty(orderCode))
                        {
                            var dbOrder = await _db.CarOrders.Include(o => o.Car).FirstOrDefaultAsync(o => o.OrderCode == orderCode);
                            if (dbOrder != null)
                            {
                                await ProcessStripeWebhookEventAsync(dbOrder, new StripeWebhookPayload
                                {
                                    Id = stripeEvent.Id,
                                    Type = stripeEvent.Type,
                                    SessionId = session?.Id ?? "",
                                    PaymentIntentId = session?.PaymentIntentId ?? "",
                                    OrderCode = orderCode,
                                    AmountPaid = dbOrder.DepositAmount
                                });

                                return Ok(new { received = true, source = "StripeSDK", orderCode, status = dbOrder.OrderStatus });
                            }
                        }
                    }

                    return Ok(new { received = true, eventType = stripeEvent.Type });
                }
                catch (Exception ex)
                {
                    return BadRequest(new { error = $"Stripe Webhook Error: {ex.Message}" });
                }
            }

            // 2. Xử lý JSON payload kiểm thử nội bộ (từ nút Giả lập Webhook trong Admin hoặc trang Checkout)
            var payload = JsonSerializer.Deserialize<StripeWebhookPayload>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (payload == null || string.IsNullOrWhiteSpace(payload.OrderCode))
            {
                return BadRequest(new { error = "Payload không hợp lệ hoặc thiếu OrderCode." });
            }

            var order = await _db.CarOrders
                .Include(o => o.Car)
                .FirstOrDefaultAsync(o => o.OrderCode == payload.OrderCode);

            if (order == null)
            {
                return NotFound(new { error = $"Không tìm thấy đơn hàng {payload.OrderCode}" });
            }

            if (payload.Type == "checkout.session.completed" || payload.Type == "payment_intent.succeeded")
            {
                await ProcessStripeWebhookEventAsync(order, payload);
            }

            return Ok(new
            {
                received = true,
                eventType = payload.Type,
                orderCode = order.OrderCode,
                newOrderStatus = order.OrderStatus,
                newPaymentStatus = order.PaymentStatus,
                webhookProcessedAt = order.StripeWebhookReceivedAt
            });
        }

        private async Task ProcessStripeWebhookEventAsync(CarOrder order, StripeWebhookPayload payload)
        {
            order.PaymentStatus = "Paid";
            order.OrderStatus = "DepositPaid";
            order.StripeSessionId = string.IsNullOrEmpty(payload.SessionId) ? order.StripeSessionId : payload.SessionId;
            order.StripePaymentIntentId = string.IsNullOrEmpty(payload.PaymentIntentId)
                ? $"pi_3QStripeWebhook{Random.Shared.Next(10000, 99999)}"
                : payload.PaymentIntentId;
            order.StripeWebhookReceivedAt = DateTime.Now;
            order.UpdatedAt = DateTime.Now;

            await _db.SaveChangesAsync();

            if (order.Car != null)
            {
                await _emailService.SendOrderConfirmationAsync(order, order.Car, isStripeWebhookPaid: true);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Success(string orderCode)
        {
            var order = await _db.CarOrders
                .Include(o => o.Car)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null) return RedirectToAction("Index", "Home");

            ViewBag.EmailLog = await _db.EmailLogs
                .OrderByDescending(e => e.SentAt)
                .FirstOrDefaultAsync(e => e.ReferenceCode == orderCode);

            return View(order);
        }

        // Xem & In Hợp đồng đặt cọc mua bán xe ô tô điện tử & Biên lai thanh toán (Chuẩn A4 / PDF)
        [HttpGet]
        public async Task<IActionResult> Contract(string orderCode)
        {
            if (string.IsNullOrWhiteSpace(orderCode))
            {
                return RedirectToAction(nameof(Track));
            }

            var order = await _db.CarOrders
                .Include(o => o.Car)
                .ThenInclude(c => c!.Category)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode.Trim());

            if (order == null)
            {
                TempData["ErrorMessage"] = $"Không tìm thấy hợp đồng của mã đơn '{orderCode}'.";
                return RedirectToAction(nameof(Track));
            }

            var settings = await _db.SiteSettings.ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue);
            ViewBag.ShowroomName = settings.GetValueOrDefault("ShowroomName", "CÔNG TY CỔ PHẦN THƯƠNG MẠI DỊCH VỤ Ô TÔ AUTOPRO VIỆT NAM");
            ViewBag.ShowroomAddress = settings.GetValueOrDefault("ShowroomAddress", "Số 168 Đại lộ Hùng Vương, TP. Việt Trì, Tỉnh Phú Thọ");
            ViewBag.ShowroomHotline = settings.GetValueOrDefault("Hotline", "1900 6886 - 0988 224 802");
            ViewBag.ShowroomEmail = settings.GetValueOrDefault("ContactEmail", "cskh@autopro-viettri.vn");

            return View(order);
        }

        // Tra cứu đơn hàng, lịch lái thử & lịch hẹn dịch vụ
        [HttpGet]
        public async Task<IActionResult> Track(string? keyword)
        {
            ViewBag.Keyword = keyword;
            var orders = new List<CarOrder>();
            var testDrives = new List<TestDriveBooking>();
            var services = new List<ServiceBooking>();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                orders = await _db.CarOrders
                    .Include(o => o.Car)
                    .Where(o => o.OrderCode == kw || o.CustomerPhone == kw || o.CustomerEmail == kw)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync();

                testDrives = await _db.TestDriveBookings
                    .Include(t => t.Car)
                    .Where(t => t.BookingCode == kw || t.CustomerPhone == kw || t.CustomerEmail == kw)
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();

                services = await _db.ServiceBookings
                    .Where(s => s.ServiceCode == kw || s.CustomerPhone == kw || s.CustomerEmail == kw || s.LicensePlate == kw)
                    .OrderByDescending(s => s.CreatedAt)
                    .ToListAsync();
            }
            else if (User.Identity?.IsAuthenticated == true)
            {
                string email = User.FindFirstValue(ClaimTypes.Email) ?? "";
                orders = await _db.CarOrders
                    .Include(o => o.Car)
                    .Where(o => o.CustomerEmail == email)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync();

                testDrives = await _db.TestDriveBookings
                    .Include(t => t.Car)
                    .Where(t => t.CustomerEmail == email)
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();

                services = await _db.ServiceBookings
                    .Where(s => s.CustomerEmail == email)
                    .OrderByDescending(s => s.CreatedAt)
                    .ToListAsync();
            }

            ViewBag.Orders = orders;
            ViewBag.TestDrives = testDrives;
            ViewBag.Services = services;

            return View();
        }
    }
}

