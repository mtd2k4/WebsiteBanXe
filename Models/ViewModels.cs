using System.ComponentModel.DataAnnotations;

namespace WebsiteBanXe.Models
{
    public class HomeViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public List<Car> FeaturedCars { get; set; } = new();
        public List<Car> BestSellerCars { get; set; } = new();
        public List<Car> NewArrivalCars { get; set; } = new();
        public List<NewsArticle> LatestNews { get; set; } = new();
        public List<FaqItem> TopFaqs { get; set; } = new();
        public List<string> Brands { get; set; } = new();
        public Dictionary<string, string> Settings { get; set; } = new();
    }

    public class CarCatalogViewModel
    {
        public List<Car> Cars { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<string> Brands { get; set; } = new();
        public List<string> FuelTypes { get; set; } = new();
        public List<int> Years { get; set; } = new();

        // Filter parameters
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public string? Brand { get; set; }
        public string? FuelType { get; set; }
        public string? Transmission { get; set; }
        public int? Seats { get; set; }
        public int? Year { get; set; }
        public string? PriceRange { get; set; } // under-700, 700-1200, 1200-2500, over-2500
        public string SortBy { get; set; } = "featured"; // featured, newest, price-asc, price-desc

        public int TotalCount { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 9;
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }

    public class CarDetailViewModel
    {
        public Car Car { get; set; } = new();
        public List<Car> RelatedCars { get; set; } = new();
        public CostBreakdown DefaultCostBreakdown { get; set; } = new();
    }

    public class CostBreakdown
    {
        public decimal ListedPrice { get; set; }
        public decimal NegotiatedPrice { get; set; }
        public string Province { get; set; } = "Hà Nội";
        public decimal RegistrationTaxRate { get; set; } = 10; // 10%, 12%, or 0% for EV
        public decimal RegistrationTaxAmount { get; set; }
        public decimal LicensePlateFee { get; set; } = 20000000;
        public decimal InspectionFee { get; set; } = 340000;
        public decimal RoadMaintenanceFee { get; set; } = 1560000;
        public decimal CivilInsuranceFee { get; set; } = 480700;
        public decimal BodyInsuranceFee { get; set; }
        public decimal TotalRollingPrice { get; set; }
    }

    public class CostEstimatorViewModel
    {
        public List<Car> Cars { get; set; } = new();
        public Car? SelectedCar { get; set; }
        public int SelectedCarId { get; set; }
        public string Province { get; set; } = "Hà Nội"; // Hà Nội, TP. Hồ Chí Minh, Phú Thọ / Tỉnh khác
        public bool IncludeBodyInsurance { get; set; } = true;
        public int LoanPercentage { get; set; } = 70; // % vay ngân hàng
        public int LoanTermYears { get; set; } = 5; // số năm vay
        public decimal InterestRatePerYear { get; set; } = 8.5m; // %/năm
        public CostBreakdown Breakdown { get; set; } = new();
        public List<InstallmentScheduleRow> Schedule { get; set; } = new();
        public decimal DownPayment { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal FirstMonthPayment { get; set; }
        public decimal TotalInterest { get; set; }
    }

    public class InstallmentScheduleRow
    {
        public int Month { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal PrincipalPayment { get; set; }
        public decimal InterestPayment { get; set; }
        public decimal TotalMonthlyPayment { get; set; }
        public decimal ClosingBalance { get; set; }
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; } = true;
        public string? ReturnUrl { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Address { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public int TotalCars { get; set; }
        public int TotalCategories { get; set; }
        public int TotalOrders { get; set; }
        public int PaidDepositOrders { get; set; }
        public int ConsultationOrders { get; set; }
        public decimal TotalDepositRevenue { get; set; }
        public decimal TotalCompletedOrderValue { get; set; }
        public int PendingTestDrives { get; set; }
        public int PendingServiceBookings { get; set; }
        public int UnreadContacts { get; set; }
        public int TotalEmailSent { get; set; }
        public int TotalCustomers { get; set; }

        public List<CarOrder> RecentOrders { get; set; } = new();
        public List<TestDriveBooking> UpcomingTestDrives { get; set; } = new();
        public List<ServiceBooking> UpcomingServices { get; set; } = new();
        public List<EmailLog> RecentEmails { get; set; } = new();
    }

    public class AdminRevenueReportViewModel
    {
        // Bộ lọc
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? SelectedBrand { get; set; }
        public string? SelectedOrderType { get; set; }
        public string PeriodPreset { get; set; } = "all"; // all, month, 3months, 6months, year
        public List<string> AvailableBrands { get; set; } = new();

        // Chỉ số KPI tổng hợp
        public int TotalOrdersCount { get; set; }
        public int ActiveOrdersCount { get; set; }
        public int CompletedOrdersCount { get; set; }
        public int CancelledOrdersCount { get; set; }
        public int PaidDepositOrdersCount { get; set; }

        public decimal TotalContractValue { get; set; } // Tổng giá trị xe (GMV) không tính đơn hủy
        public decimal TotalRollingValue { get; set; } // Tổng giá trị lăn bánh dự kiến
        public decimal TotalDepositCollected { get; set; } // Tổng tiền cọc đã thanh toán (Paid)
        public decimal CompletedSalesRevenue { get; set; } // Doanh thu các đơn đã đặt cọc / đang giao / hoàn tất
        public decimal ServiceRevenue { get; set; } // Doanh thu xưởng dịch vụ 3S
        public int CompletedServiceCount { get; set; }
        public decimal AverageOrderValue { get; set; } // Giá trị trung bình / đơn

        // Cơ cấu trả thẳng vs trả góp
        public int FullPaymentCount { get; set; }
        public int InstallmentCount { get; set; }
        public decimal FullPaymentRevenue { get; set; }
        public decimal InstallmentRevenue { get; set; }

        // Dữ liệu biểu đồ & bảng thống kê
        public List<MonthlyRevenueItem> MonthlyRevenues { get; set; } = new();
        public List<BrandRevenueItem> BrandRevenues { get; set; } = new();
        public List<CarModelRevenueItem> TopCarRevenues { get; set; } = new();
        public List<CarOrder> FilteredOrders { get; set; } = new();
        public List<CarOrder> PagedOrders { get; set; } = new();
        public AdminPaginationViewModel? Pagination { get; set; }
    }

    public class AdminPaginationViewModel
    {
        public string ActionName { get; set; } = string.Empty;
        public string ControllerName { get; set; } = "Admin";
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 5;
        public int TotalItems { get; set; }
        public int TotalPages => Math.Max(1, (int)Math.Ceiling((double)TotalItems / Math.Max(1, PageSize)));
        public int StartItem => TotalItems == 0 ? 0 : (CurrentPage - 1) * PageSize + 1;
        public int EndItem => Math.Min(TotalItems, CurrentPage * PageSize);
        public Dictionary<string, string?> RouteValues { get; set; } = new();
    }

    public class MonthlyRevenueItem
    {
        public string MonthLabel { get; set; } = string.Empty; // VD: "06/2026"
        public int Year { get; set; }
        public int Month { get; set; }
        public int OrderCount { get; set; }
        public int PaidDepositCount { get; set; }
        public decimal ContractRevenue { get; set; }
        public decimal DepositRevenue { get; set; }
        public decimal ServiceRevenue { get; set; }
    }

    public class BrandRevenueItem
    {
        public string Brand { get; set; } = string.Empty;
        public int OrderCount { get; set; }
        public int PaidDepositCount { get; set; }
        public decimal ContractRevenue { get; set; }
        public decimal DepositRevenue { get; set; }
        public decimal SharePercentage { get; set; }
    }

    public class CarModelRevenueItem
    {
        public int CarId { get; set; }
        public string CarName { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int OrderCount { get; set; }
        public int PaidDepositCount { get; set; }
        public decimal TotalContractRevenue { get; set; }
        public decimal TotalDepositRevenue { get; set; }
    }

    public class StripeWebhookPayload
    {
        public string Id { get; set; } = string.Empty;
        public string Type { get; set; } = "checkout.session.completed";
        public string SessionId { get; set; } = string.Empty;
        public string PaymentIntentId { get; set; } = string.Empty;
        public string OrderCode { get; set; } = string.Empty;
        public decimal AmountPaid { get; set; }
    }

    public class CustomerProfileViewModel
    {
        public AppUser User { get; set; } = new();
        public string ActiveTab { get; set; } = "orders";
        public List<CarOrder> Orders { get; set; } = new();
        public List<TestDriveBooking> TestDrives { get; set; } = new();
        public List<ServiceBooking> ServiceBookings { get; set; } = new();

        public int TotalOrders => Orders.Count;
        public int PaidDepositCount => Orders.Count(o => o.PaymentStatus == "Paid");
        public decimal TotalDepositedAmount => Orders.Where(o => o.PaymentStatus == "Paid").Sum(o => o.DepositAmount);
        public int ActiveAppointmentsCount =>
            TestDrives.Count(t => t.Status != "Cancelled") +
            ServiceBookings.Count(s => s.Status != "Cancelled");
    }

    public class LiveChatRequest
    {
        public string? Message { get; set; }
    }

    public class LiveChatLeadRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Note { get; set; }
    }
}

