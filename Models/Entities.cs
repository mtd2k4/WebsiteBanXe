using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebsiteBanXe.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string Slug { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(100)]
        public string? IconClass { get; set; } = "bi-car-front-fill";

        [StringLength(300)]
        public string? ImageUrl { get; set; }

        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }

    public class Car
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên xe")]
        [StringLength(180)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Slug { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập hãng xe")]
        [StringLength(80)]
        public string Brand { get; set; } = string.Empty;

        [StringLength(50)]
        public string? ModelCode { get; set; }

        public int Year { get; set; } = 2026;

        [StringLength(50)]
        public string Condition { get; set; } = "Xe mới 100%";

        [Required]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal? DiscountPrice { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal DepositAmount { get; set; } = 20000000;

        // Hình ảnh chuẩn đề cương: Thumbnail, Banner, và bộ sưu tập Gallery
        [StringLength(500)]
        public string ThumbnailUrl { get; set; } = string.Empty;

        [StringLength(500)]
        public string BannerUrl { get; set; } = string.Empty;

        // Thông số kỹ thuật chi tiết
        [StringLength(50)]
        public string FuelType { get; set; } = "Xăng"; // Xăng, Dầu Diesel, Điện (EV), Hybrid

        [StringLength(100)]
        public string Transmission { get; set; } = "Tự động 8 cấp (8AT)";

        [StringLength(80)]
        public string DriveType { get; set; } = "AWD (2 cầu toàn thời gian)";

        [StringLength(150)]
        public string Engine { get; set; } = string.Empty;

        [StringLength(100)]
        public string HorsePower { get; set; } = string.Empty;

        [StringLength(100)]
        public string Torque { get; set; } = string.Empty;

        [StringLength(100)]
        public string FuelConsumption { get; set; } = string.Empty;

        [StringLength(100)]
        public string Dimensions { get; set; } = string.Empty;

        [StringLength(50)]
        public string Wheelbase { get; set; } = string.Empty;

        [StringLength(50)]
        public string GroundClearance { get; set; } = string.Empty;

        public int Seats { get; set; } = 5;

        [StringLength(300)]
        public string ExteriorColors { get; set; } = "Trắng Ngọc Trai, Đen Obsidian, Đỏ Ruby, Xanh Cavansite, Bạc Iridium";

        [StringLength(250)]
        public string InteriorColors { get; set; } = "Đen Da Nappa, Nâu Cognac, Kem Macchiato";

        public string SafetyFeatures { get; set; } = string.Empty;
        public string ComfortFeatures { get; set; } = string.Empty;

        [StringLength(600)]
        public string ShortDescription { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int StockQuantity { get; set; } = 5;
        public bool IsFeatured { get; set; } = true;
        public bool IsBestSeller { get; set; } = false;
        public bool IsNewArrival { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public int ViewCount { get; set; } = 120;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        public decimal EffectivePrice => DiscountPrice.HasValue && DiscountPrice.Value > 0 && DiscountPrice.Value < Price
            ? DiscountPrice.Value
            : Price;

        public ICollection<CarImage> GalleryImages { get; set; } = new List<CarImage>();
        public ICollection<CarOrder> Orders { get; set; } = new List<CarOrder>();
        public ICollection<TestDriveBooking> TestDrives { get; set; } = new List<TestDriveBooking>();
    }

    public class CarImage
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }

        [Required]
        [StringLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Caption { get; set; }

        [StringLength(50)]
        public string ImageType { get; set; } = "Ngoại thất"; // Ngoại thất, Nội thất, Khoang lái, Chi tiết

        public int DisplayOrder { get; set; } = 1;
    }

    public class AppUser
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string PasswordHash { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Address { get; set; }

        [StringLength(30)]
        public string Role { get; set; } = "Customer"; // Admin, Staff, Customer

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<CarOrder> Orders { get; set; } = new List<CarOrder>();
        public ICollection<TestDriveBooking> TestDrives { get; set; } = new List<TestDriveBooking>();
        public ICollection<ServiceBooking> ServiceBookings { get; set; } = new List<ServiceBooking>();
    }

    public class CarOrder
    {
        public int Id { get; set; }

        [Required]
        [StringLength(40)]
        public string OrderCode { get; set; } = string.Empty;

        public int CarId { get; set; }
        public Car? Car { get; set; }

        public int? UserId { get; set; }
        public AppUser? User { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [StringLength(120)]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(30)]
        public string CustomerPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ Email")]
        [EmailAddress]
        [StringLength(150)]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ liên hệ")]
        [StringLength(300)]
        public string CustomerAddress { get; set; } = string.Empty;

        [StringLength(30)]
        public string? IdentityNumber { get; set; }

        [StringLength(80)]
        public string SelectedColor { get; set; } = "Trắng Ngọc Trai";

        [StringLength(80)]
        public string InteriorColor { get; set; } = "Đen Da Nappa";

        [StringLength(50)]
        public string PaymentPlan { get; set; } = "FullPayment"; // FullPayment (Trả thẳng), Installment (Trả góp)

        [StringLength(80)]
        public string RegistrationProvince { get; set; } = "Phú Thọ / Tỉnh khác";

        // Hình thức đặt xe theo đề cương:
        // "ConsultationOnly" = Yêu cầu tư vấn giữ xe (Không cọc)
        // "StripeDeposit" = Đặt cọc trực tuyến qua Stripe Checkout
        [Required]
        [StringLength(40)]
        public string OrderType { get; set; } = "StripeDeposit";

        [Column(TypeName = "decimal(18,0)")]
        public decimal CarPrice { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal EstimatedRollingPrice { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal DepositAmount { get; set; }

        // Trạng thái thanh toán cọc: Unpaid, Paid, NotRequired, Refunded
        [StringLength(30)]
        public string PaymentStatus { get; set; } = "Unpaid";

        [StringLength(200)]
        public string? StripeSessionId { get; set; }

        [StringLength(200)]
        public string? StripePaymentIntentId { get; set; }

        public DateTime? StripeWebhookReceivedAt { get; set; }

        // Trạng thái đơn hàng: Pending, ConsultationConfirmed, DepositPaid, ProcessingDelivery, Completed, Cancelled
        [StringLength(40)]
        public string OrderStatus { get; set; } = "Pending";

        [StringLength(1000)]
        public string? CustomerNote { get; set; }

        [StringLength(1000)]
        public string? AdminNote { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }

    public class TestDriveBooking
    {
        public int Id { get; set; }

        [Required]
        [StringLength(40)]
        public string BookingCode { get; set; } = string.Empty;

        public int CarId { get; set; }
        public Car? Car { get; set; }

        public int? UserId { get; set; }
        public AppUser? User { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [StringLength(120)]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(30)]
        public string CustomerPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress]
        [StringLength(150)]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn ngày lái thử")]
        public DateTime PreferredDate { get; set; } = DateTime.Today.AddDays(2);

        [Required]
        [StringLength(60)]
        public string PreferredTimeSlot { get; set; } = "09:00 - 10:30 (Buổi sáng)";

        [Required]
        [StringLength(200)]
        public string ShowroomLocation { get; set; } = "Showroom AutoPro Việt Trì - Đại lộ Hùng Vương, Phú Thọ";

        [StringLength(50)]
        public string? DriverLicenseNumber { get; set; }

        [StringLength(800)]
        public string? Note { get; set; }

        // Pending, Confirmed, Completed, Cancelled
        [StringLength(30)]
        public string Status { get; set; } = "Pending";

        [StringLength(500)]
        public string? AdminNote { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class ServiceBooking
    {
        public int Id { get; set; }

        [Required]
        [StringLength(40)]
        public string ServiceCode { get; set; } = string.Empty;

        public int? UserId { get; set; }
        public AppUser? User { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [StringLength(120)]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(30)]
        public string CustomerPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress]
        [StringLength(150)]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập dòng xe của bạn")]
        [StringLength(120)]
        public string CarModel { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập biển số xe")]
        [StringLength(30)]
        public string LicensePlate { get; set; } = string.Empty;

        public int CurrentMileage { get; set; } = 10000;

        [Required]
        [StringLength(120)]
        public string ServiceType { get; set; } = "Bảo dưỡng định kỳ tiêu chuẩn";

        [Required]
        public DateTime AppointmentDate { get; set; } = DateTime.Today.AddDays(1);

        [Required]
        [StringLength(60)]
        public string AppointmentTimeSlot { get; set; } = "08:00 - 09:30";

        [Required]
        [StringLength(200)]
        public string ShowroomLocation { get; set; } = "Xưởng Dịch vụ 3S AutoPro Việt Trì - Phú Thọ";

        [StringLength(1000)]
        public string? SymptomDescription { get; set; }

        // Pending, Confirmed, InProgress, Completed, Cancelled
        [StringLength(30)]
        public string Status { get; set; } = "Pending";

        [Column(TypeName = "decimal(18,0)")]
        public decimal? EstimatedCost { get; set; }

        [StringLength(500)]
        public string? AdminNote { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class NewsArticle
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề bài viết")]
        [StringLength(250)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(260)]
        public string Slug { get; set; } = string.Empty;

        [StringLength(80)]
        public string Category { get; set; } = "Đánh giá xe"; // Đánh giá xe, Khuyến mãi, Kinh nghiệm lái xe, Tin thị trường

        [StringLength(500)]
        public string Summary { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        [StringLength(500)]
        public string ThumbnailUrl { get; set; } = string.Empty;

        [StringLength(100)]
        public string Author { get; set; } = "Ban Biên Tập AutoPro";

        public int ViewCount { get; set; } = 85;
        public bool IsFeatured { get; set; } = true;
        public bool IsPublished { get; set; } = true;
        public DateTime PublishedAt { get; set; } = DateTime.Now;
    }

    public class FaqItem
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string Category { get; set; } = "Mua xe & Đặt cọc Stripe";

        [Required(ErrorMessage = "Vui lòng nhập câu hỏi")]
        [StringLength(300)]
        public string Question { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập câu trả lời")]
        public string Answer { get; set; } = string.Empty;

        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }

    public class ContactMessage
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập chủ đề tư vấn")]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        public int? InterestedCarId { get; set; }
        public Car? InterestedCar { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung tin nhắn")]
        [StringLength(2000)]
        public string Message { get; set; } = string.Empty;

        // New, Replied, Closed
        [StringLength(30)]
        public string Status { get; set; } = "New";

        [StringLength(1500)]
        public string? AdminReply { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? RepliedAt { get; set; }
    }

    public class EmailLog
    {
        public int Id { get; set; }

        [StringLength(150)]
        public string ToEmail { get; set; } = string.Empty;

        [StringLength(120)]
        public string ToName { get; set; } = string.Empty;

        [StringLength(250)]
        public string Subject { get; set; } = string.Empty;

        public string BodyHtml { get; set; } = string.Empty;

        // OrderConsultation, StripeDepositReceipt, TestDriveConfirmation, ServiceAppointmentConfirmation, ContactConfirmation, OrderStatusUpdate
        [StringLength(60)]
        public string EmailType { get; set; } = string.Empty;

        [StringLength(60)]
        public string? ReferenceCode { get; set; }

        public bool IsSuccess { get; set; } = true;

        [StringLength(500)]
        public string StatusMessage { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.Now;
    }

    public class SiteSetting
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string SettingKey { get; set; } = string.Empty;

        public string SettingValue { get; set; } = string.Empty;

        [StringLength(60)]
        public string SettingGroup { get; set; } = "General"; // General, Contact, Stripe, Smtp, Hero

        [StringLength(250)]
        public string? Description { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}

