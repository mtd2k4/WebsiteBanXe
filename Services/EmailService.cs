using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using WebsiteBanXe.Data;
using WebsiteBanXe.Models;

namespace WebsiteBanXe.Services
{
    public class EmailService
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<EmailService> _logger;

        public EmailService(ApplicationDbContext db, ILogger<EmailService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<EmailLog> SendOrderConfirmationAsync(CarOrder order, Car car, bool isStripeWebhookPaid = false)
        {
            string emailType = isStripeWebhookPaid
                ? "StripeDepositReceipt"
                : (order.OrderType == "StripeDeposit" ? "OrderCreatedDepositPending" : "OrderConsultation");

            string subject = isStripeWebhookPaid
                ? $"[AutoPro Showroom] Xác nhận thanh toán đặt cọc thành công - Đơn #{order.OrderCode}"
                : (order.OrderType == "StripeDeposit"
                    ? $"[AutoPro Showroom] Tiếp nhận đơn đặt cọc xe {car.Name} - Mã #{order.OrderCode}"
                    : $"[AutoPro Showroom] Xác nhận yêu cầu tư vấn & giữ xe {car.Name} - Mã #{order.OrderCode}");

            string badgeHtml = isStripeWebhookPaid
                ? "<span style='background:#16a34a;color:#fff;padding:6px 14px;border-radius:20px;font-weight:700;'>ĐÃ THANH TOÁN CỌC QUA STRIPE</span>"
                : (order.OrderType == "StripeDeposit"
                    ? "<span style='background:#d97706;color:#fff;padding:6px 14px;border-radius:20px;font-weight:700;'>CHỜ THANH TOÁN STRIPE CHECKOUT</span>"
                    : "<span style='background:#2563eb;color:#fff;padding:6px 14px;border-radius:20px;font-weight:700;'>YÊU CẦU TƯ VẤN (KHÔNG CỌC)</span>");

            string body = $@"
<div style='font-family:Segoe UI,Arial,sans-serif;max-width:650px;margin:0 auto;border:1px solid #e2e8f0;border-radius:12px;overflow:hidden;background:#ffffff;'>
    <div style='background:linear-gradient(135deg,#0f172a,#1e293b);color:#ffffff;padding:24px 30px;'>
        <h2 style='margin:0;font-size:22px;'>AUTOPRO SHOWROOM VIỆT TRÌ</h2>
        <p style='margin:6px 0 0;color:#94a3b8;font-size:14px;'>Hệ thống phân phối Ô tô Chính hãng & Đặt xe Trực tuyến</p>
    </div>
    <div style='padding:28px 30px;color:#1e293b;line-height:1.6;'>
        <p>Xin chào <strong>{WebUtility.HtmlEncode(order.CustomerName)}</strong>,</p>
        <p>Cảm ơn quý khách đã tin tưởng lựa chọn <strong>AutoPro Showroom</strong>. Hệ thống tự động gửi thông tin xác nhận đơn đặt xe của quý khách như sau:</p>
        <div style='margin:16px 0;'>{badgeHtml}</div>
        <table style='width:100%;border-collapse:collapse;margin:18px 0;font-size:14px;'>
            <tr style='background:#f8fafc;'><td style='padding:10px 12px;border:1px solid #e2e8f0;font-weight:600;'>Mã đơn hàng</td><td style='padding:10px 12px;border:1px solid #e2e8f0;color:#dc2626;font-weight:700;'>{order.OrderCode}</td></tr>
            <tr><td style='padding:10px 12px;border:1px solid #e2e8f0;font-weight:600;'>Mẫu xe đặt mua</td><td style='padding:10px 12px;border:1px solid #e2e8f0;font-weight:700;'>{WebUtility.HtmlEncode(car.Name)} ({car.Year})</td></tr>
            <tr style='background:#f8fafc;'><td style='padding:10px 12px;border:1px solid #e2e8f0;font-weight:600;'>Màu ngoại thất / Nội thất</td><td style='padding:10px 12px;border:1px solid #e2e8f0;'>{WebUtility.HtmlEncode(order.SelectedColor)} / {WebUtility.HtmlEncode(order.InteriorColor)}</td></tr>
            <tr><td style='padding:10px 12px;border:1px solid #e2e8f0;font-weight:600;'>Phương thức mua</td><td style='padding:10px 12px;border:1px solid #e2e8f0;'>{(order.PaymentPlan == "Installment" ? "Mua trả góp qua Ngân hàng" : "Thanh toán trả thẳng 100%")}</td></tr>
            <tr style='background:#f8fafc;'><td style='padding:10px 12px;border:1px solid #e2e8f0;font-weight:600;'>Giá xe ưu đãi</td><td style='padding:10px 12px;border:1px solid #e2e8f0;font-weight:700;'>{order.CarPrice:N0} VNĐ</td></tr>
            <tr><td style='padding:10px 12px;border:1px solid #e2e8f0;font-weight:600;'>Giá lăn bánh tạm tính ({WebUtility.HtmlEncode(order.RegistrationProvince)})</td><td style='padding:10px 12px;border:1px solid #e2e8f0;'>{order.EstimatedRollingPrice:N0} VNĐ</td></tr>
            <tr style='background:#f8fafc;'><td style='padding:10px 12px;border:1px solid #e2e8f0;font-weight:600;'>Số tiền đặt cọc</td><td style='padding:10px 12px;border:1px solid #e2e8f0;color:#16a34a;font-weight:700;'>{(order.OrderType == "StripeDeposit" ? $"{order.DepositAmount:N0} VNĐ (Stripe Checkout)" : "0 VNĐ (Tư vấn không cọc)")}</td></tr>
            <tr><td style='padding:10px 12px;border:1px solid #e2e8f0;font-weight:600;'>Trạng thái thanh toán</td><td style='padding:10px 12px;border:1px solid #e2e8f0;'>{order.PaymentStatus} {(string.IsNullOrEmpty(order.StripePaymentIntentId) ? "" : $"(Mã GD: {order.StripePaymentIntentId})")}</td></tr>
        </table>
        <p>Chuyên viên tư vấn bán hàng của AutoPro sẽ liên hệ với quý khách qua số điện thoại <strong>{WebUtility.HtmlEncode(order.CustomerPhone)}</strong> trong vòng 15 phút để hỗ trợ thủ tục hợp đồng và bàn giao xe.</p>
        <p style='margin-top:20px;font-size:13px;color:#64748b;'>Mọi thắc mắc xin liên hệ Hotline: <strong>1900 6886</strong> hoặc trực tiếp tại Showroom: Đại lộ Hùng Vương, TP. Việt Trì, Phú Thọ.</p>
    </div>
</div>";

            return await DispatchAndLogEmailAsync(order.CustomerEmail, order.CustomerName, subject, body, emailType, order.OrderCode);
        }

        public async Task<EmailLog> SendTestDriveConfirmationAsync(TestDriveBooking booking, Car car)
        {
            string subject = $"[AutoPro Showroom] Xác nhận đăng ký lái thử xe {car.Name} - Mã #{booking.BookingCode}";
            string body = $@"
<div style='font-family:Segoe UI,Arial,sans-serif;max-width:650px;margin:0 auto;border:1px solid #e2e8f0;border-radius:12px;overflow:hidden;background:#ffffff;'>
    <div style='background:linear-gradient(135deg,#0f172a,#1d4ed8);color:#ffffff;padding:22px 28px;'>
        <h2 style='margin:0;font-size:20px;'>XÁC NHẬN ĐĂNG KÝ LÁI THỬ Ô TÔ</h2>
        <p style='margin:5px 0 0;color:#bfdbfe;font-size:13px;'>Mã lịch hẹn: {booking.BookingCode}</p>
    </div>
    <div style='padding:25px 28px;color:#1e293b;line-height:1.6;'>
        <p>Kính gửi quý khách <strong>{WebUtility.HtmlEncode(booking.CustomerName)}</strong>,</p>
        <p>AutoPro Showroom xác nhận đã tiếp nhận yêu cầu đăng ký trải nghiệm lái thử mẫu xe <strong>{WebUtility.HtmlEncode(car.Name)}</strong>:</p>
        <ul style='background:#f8fafc;padding:16px 32px;border-radius:8px;border:1px solid #e2e8f0;'>
            <li><strong>Mẫu xe lái thử:</strong> {WebUtility.HtmlEncode(car.Name)} ({car.Brand})</li>
            <li><strong>Ngày hẹn lái thử:</strong> {booking.PreferredDate:dd/MM/yyyy}</li>
            <li><strong>Khung giờ:</strong> {WebUtility.HtmlEncode(booking.PreferredTimeSlot)}</li>
            <li><strong>Địa điểm Showroom:</strong> {WebUtility.HtmlEncode(booking.ShowroomLocation)}</li>
            <li><strong>Số GPLX:</strong> {WebUtility.HtmlEncode(booking.DriverLicenseNumber ?? "Xuất trình khi đến Showroom")}</li>
        </ul>
        <p>Quý khách vui lòng mang theo Giấy phép lái xe hạng B1/B2 còn hiệu lực khi đến tham gia lái thử.</p>
    </div>
</div>";

            return await DispatchAndLogEmailAsync(booking.CustomerEmail, booking.CustomerName, subject, body, "TestDriveConfirmation", booking.BookingCode);
        }

        public async Task<EmailLog> SendServiceBookingConfirmationAsync(ServiceBooking booking)
        {
            string subject = $"[AutoPro Service 3S] Xác nhận đặt hẹn dịch vụ bảo dưỡng - Mã #{booking.ServiceCode}";
            string body = $@"
<div style='font-family:Segoe UI,Arial,sans-serif;max-width:650px;margin:0 auto;border:1px solid #e2e8f0;border-radius:12px;overflow:hidden;background:#ffffff;'>
    <div style='background:linear-gradient(135deg,#0f172a,#047857);color:#ffffff;padding:22px 28px;'>
        <h2 style='margin:0;font-size:20px;'>XÁC NHẬN ĐẶT LỊCH DỊCH VỤ & BẢO DƯỠNG 3S</h2>
        <p style='margin:5px 0 0;color:#a7f3d0;font-size:13px;'>Mã phiếu dịch vụ: {booking.ServiceCode}</p>
    </div>
    <div style='padding:25px 28px;color:#1e293b;line-height:1.6;'>
        <p>Xin chào quý khách <strong>{WebUtility.HtmlEncode(booking.CustomerName)}</strong>,</p>
        <p>Xưởng Dịch vụ Chính hãng 3S AutoPro đã ghi nhận lịch hẹn bảo dưỡng/sửa chữa của quý khách:</p>
        <ul style='background:#f8fafc;padding:16px 32px;border-radius:8px;border:1px solid #e2e8f0;'>
            <li><strong>Dòng xe & Biển số:</strong> {WebUtility.HtmlEncode(booking.CarModel)} - Biển số: <strong>{WebUtility.HtmlEncode(booking.LicensePlate)}</strong></li>
            <li><strong>Số ODO hiện tại:</strong> {booking.CurrentMileage:N0} km</li>
            <li><strong>Hạng mục dịch vụ:</strong> {WebUtility.HtmlEncode(booking.ServiceType)}</li>
            <li><strong>Thời gian hẹn:</strong> {booking.AppointmentDate:dd/MM/yyyy} ({WebUtility.HtmlEncode(booking.AppointmentTimeSlot)})</li>
            <li><strong>Xưởng dịch vụ:</strong> {WebUtility.HtmlEncode(booking.ShowroomLocation)}</li>
        </ul>
        <p>Cố vấn dịch vụ sẽ đón tiếp quý khách đúng khung giờ đã đặt để tiết kiệm thời gian chờ đợi.</p>
    </div>
</div>";

            return await DispatchAndLogEmailAsync(booking.CustomerEmail, booking.CustomerName, subject, body, "ServiceAppointmentConfirmation", booking.ServiceCode);
        }

        public async Task<EmailLog> SendContactConfirmationAsync(ContactMessage contact)
        {
            string subject = $"[AutoPro Showroom] Xác nhận đã nhận yêu cầu tư vấn: {contact.Subject}";
            string body = $@"
<div style='font-family:Segoe UI,Arial,sans-serif;max-width:650px;margin:0 auto;border:1px solid #e2e8f0;border-radius:12px;overflow:hidden;background:#ffffff;'>
    <div style='background:#0f172a;color:#ffffff;padding:22px 28px;'>
        <h2 style='margin:0;font-size:20px;'>CẢM ƠN QUÝ KHÁCH ĐÃ LIÊN HỆ AUTOPRO SHOWROOM</h2>
    </div>
    <div style='padding:25px 28px;color:#1e293b;line-height:1.6;'>
        <p>Xin chào <strong>{WebUtility.HtmlEncode(contact.FullName)}</strong>,</p>
        <p>Hệ thống AutoPro đã nhận được yêu cầu liên hệ/tư vấn của quý khách với nội dung:</p>
        <blockquote style='background:#f8fafc;border-left:4px solid #dc2626;padding:12px 16px;margin:16px 0;'>
            <strong>Chủ đề:</strong> {WebUtility.HtmlEncode(contact.Subject)}<br/>
            <strong>Nội dung:</strong> {WebUtility.HtmlEncode(contact.Message)}
        </blockquote>
        <p>Bộ phận Chăm sóc Khách hàng sẽ phản hồi qua điện thoại ({WebUtility.HtmlEncode(contact.Phone)}) hoặc email trong thời gian sớm nhất.</p>
    </div>
</div>";

            return await DispatchAndLogEmailAsync(contact.Email, contact.FullName, subject, body, "ContactConfirmation", $"CT-{contact.Id}");
        }

        public async Task<EmailLog> SendTestSmtpEmailAsync(string toEmail)
        {
            string subject = "[AutoPro Showroom] Kiểm tra kết nối máy chủ gửi mail SMTP thành công";
            string body = $@"
<div style='font-family:Inter,Arial,sans-serif;max-width:600px;margin:0 auto;border:1px solid #e2e8f0;border-radius:14px;overflow:hidden;background:#ffffff;'>
    <div style='background:linear-gradient(135deg,#0f172a,#1e293b);color:#ffffff;padding:24px 28px;'>
        <div style='font-size:12px;letter-spacing:1.5px;text-transform:uppercase;color:#38bdf8;font-weight:700;'>AUTOPRO SHOWROOM 3S • SMTP DIAGNOSTIC</div>
        <h2 style='margin:6px 0 0;font-size:20px;'>Kết Nối Máy Chủ Email SMTP Hoạt Động Tốt!</h2>
    </div>
    <div style='padding:24px 28px;color:#1e293b;line-height:1.65;'>
        <p>Xin chào Quản trị viên,</p>
        <p>Đây là email kiểm thử tự động được gửi trực tiếp từ <strong>Trung tâm Cấu hình Hệ thống (/Admin/Settings)</strong> của Website Bán Xe Ô Tô Trực Tuyến AutoPro.</p>
        <div style='background:#f0fdf4;border:1px solid #bbf7d0;border-radius:10px;padding:14px 18px;margin:16px 0;color:#166534;'>
            <strong>Trạng thái:</strong> Cấu hình SMTP hiện tại đã sẵn sàng gửi email thật tự động cho các nghiệp vụ:
            <ul style='margin:8px 0 0;padding-left:20px;'>
                <li>Xác nhận đặt cọc xe & biên nhận thanh toán Stripe Checkout</li>
                <li>Xác nhận lịch hẹn lái thử xe (Test Drive)</li>
                <li>Xác nhận phiếu đặt lịch bảo dưỡng & dịch vụ 3S</li>
                <li>Phản hồi yêu cầu liên hệ & tư vấn trả góp</li>
            </ul>
        </div>
        <p style='font-size:13px;color:#64748b;margin-top:20px;'>Thời gian kiểm thử: {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
    </div>
</div>";

            return await DispatchAndLogEmailAsync(toEmail, "Quản trị viên AutoPro", subject, body, "SmtpTest", $"TEST-{DateTime.Now:HHmmss}");
        }

        private async Task<EmailLog> DispatchAndLogEmailAsync(string toEmail, string toName, string subject, string htmlBody, string emailType, string? refCode)
        {
            var settings = await _db.SiteSettings
                .Where(s => s.SettingGroup == "Smtp")
                .ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue);

            settings.TryGetValue("SmtpHost", out var smtpHost);
            settings.TryGetValue("SmtpPort", out var smtpPortStr);
            settings.TryGetValue("SmtpUser", out var smtpUser);
            settings.TryGetValue("SmtpPass", out var smtpPass);
            settings.TryGetValue("SmtpFromEmail", out var fromEmail);
            settings.TryGetValue("SmtpFromName", out var fromName);

            smtpHost = smtpHost?.Trim();
            smtpUser = smtpUser?.Trim();
            // Tự động loại bỏ khoảng trắng trong Google App Password (ví dụ: "abcd efgh ijkl mnop" -> "abcdefghijklmnop")
            var cleanSmtpPass = smtpPass?.Replace(" ", "").Trim();

            bool sentRealSmtp = false;
            string statusMessage = "Đã tạo & lưu email xác nhận tự động (Chế độ SMTP Sandbox / Lưu hộp thư hệ thống)";

            if (!string.IsNullOrWhiteSpace(smtpHost) &&
                !string.IsNullOrWhiteSpace(smtpUser) &&
                !string.IsNullOrWhiteSpace(cleanSmtpPass) &&
                !cleanSmtpPass.Contains("your-app-password", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    int port = int.TryParse(smtpPortStr, out var p) ? p : 587;
                    using var client = new SmtpClient(smtpHost, port)
                    {
                        UseDefaultCredentials = false,
                        Credentials = new NetworkCredential(smtpUser, cleanSmtpPass),
                        EnableSsl = true,
                        DeliveryMethod = SmtpDeliveryMethod.Network,
                        Timeout = 10000
                    };

                    var senderEmail = (!string.IsNullOrWhiteSpace(fromEmail) && fromEmail.Contains('@')) ? fromEmail.Trim() : smtpUser;
                    // Với Gmail SMTP, địa chỉ From nên khớp với tài khoản xác thực hoặc dùng smtpUser để tránh bị chặn
                    if (smtpHost.Contains("gmail.com", StringComparison.OrdinalIgnoreCase))
                    {
                        senderEmail = smtpUser;
                    }

                    var mail = new MailMessage
                    {
                        From = new MailAddress(senderEmail, string.IsNullOrWhiteSpace(fromName) ? "AutoPro Showroom" : fromName),
                        Subject = subject,
                        Body = htmlBody,
                        IsBodyHtml = true
                    };
                    mail.To.Add(new MailAddress(toEmail, toName));

                    await client.SendMailAsync(mail);
                    sentRealSmtp = true;
                    statusMessage = $"Đã gửi thành công qua máy chủ SMTP ({smtpHost}:{port})";
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Không thể kết nối SMTP ngoài, chuyển sang lưu vào hộp thư EmailLogs nội bộ.");
                    statusMessage = $"Đã lưu vào hộp thư hệ thống (SMTP: {ex.Message})";
                }
            }

            var log = new EmailLog
            {
                ToEmail = toEmail,
                ToName = toName,
                Subject = subject,
                BodyHtml = htmlBody,
                EmailType = emailType,
                ReferenceCode = refCode,
                IsSuccess = true,
                StatusMessage = sentRealSmtp ? statusMessage : statusMessage,
                SentAt = DateTime.Now
            };

            _db.EmailLogs.Add(log);
            await _db.SaveChangesAsync();
            return log;
        }
    }
}

