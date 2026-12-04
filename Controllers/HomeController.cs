using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanXe.Data;
using WebsiteBanXe.Models;
using WebsiteBanXe.Services;

namespace WebsiteBanXe.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly CarCostService _costService;
        private readonly EmailService _emailService;

        public HomeController(ApplicationDbContext db, CarCostService costService, EmailService emailService)
        {
            _db = db;
            _costService = costService;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index()
        {
            var settings = await _db.SiteSettings.ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue);

            var vm = new HomeViewModel
            {
                Categories = await _db.Categories
                    .Where(c => c.IsActive)
                    .Include(c => c.Cars)
                    .OrderBy(c => c.DisplayOrder)
                    .ToListAsync(),
                FeaturedCars = await _db.Cars
                    .Include(c => c.Category)
                    .Where(c => c.IsActive && c.IsFeatured)
                    .OrderByDescending(c => c.Id)
                    .Take(6)
                    .ToListAsync(),
                BestSellerCars = await _db.Cars
                    .Include(c => c.Category)
                    .Where(c => c.IsActive && c.IsBestSeller)
                    .Take(4)
                    .ToListAsync(),
                NewArrivalCars = await _db.Cars
                    .Include(c => c.Category)
                    .Where(c => c.IsActive && c.IsNewArrival)
                    .Take(4)
                    .ToListAsync(),
                LatestNews = await _db.NewsArticles
                    .Where(n => n.IsPublished)
                    .OrderByDescending(n => n.PublishedAt)
                    .Take(3)
                    .ToListAsync(),
                TopFaqs = await _db.FaqItems
                    .Where(f => f.IsActive)
                    .OrderBy(f => f.DisplayOrder)
                    .Take(5)
                    .ToListAsync(),
                Brands = await _db.Cars
                    .Where(c => c.IsActive)
                    .Select(c => c.Brand)
                    .Distinct()
                    .OrderBy(b => b)
                    .ToListAsync(),
                Settings = settings
            };

            return View(vm);
        }

        // Trang Dự toán chi phí lăn bánh & Trả góp ngân hàng
        public async Task<IActionResult> CostEstimator(
            int? carId,
            string province = "Hà Nội",
            bool includeBodyInsurance = true,
            int loanPercentage = 70,
            int loanTermYears = 5,
            decimal interestRate = 8.5m)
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

            var vm = new CostEstimatorViewModel
            {
                Cars = cars,
                SelectedCar = selectedCar,
                SelectedCarId = selectedCar?.Id ?? 0,
                Province = province,
                IncludeBodyInsurance = includeBodyInsurance,
                LoanPercentage = Math.Clamp(loanPercentage, 10, 85),
                LoanTermYears = Math.Clamp(loanTermYears, 1, 8),
                InterestRatePerYear = interestRate <= 0 ? 8.5m : interestRate
            };

            if (selectedCar != null)
            {
                vm.Breakdown = _costService.CalculateRollingCost(selectedCar, province, includeBodyInsurance);
                vm.Schedule = _costService.CalculateInstallmentSchedule(
                    selectedCar.EffectivePrice,
                    vm.LoanPercentage,
                    vm.LoanTermYears,
                    vm.InterestRatePerYear);

                vm.LoanAmount = Math.Round(selectedCar.EffectivePrice * (vm.LoanPercentage / 100m), 0);
                vm.DownPayment = (selectedCar.EffectivePrice - vm.LoanAmount) + (vm.Breakdown.TotalRollingPrice - selectedCar.EffectivePrice);
                vm.FirstMonthPayment = vm.Schedule.FirstOrDefault()?.TotalMonthlyPayment ?? 0;
                vm.TotalInterest = vm.Schedule.Sum(r => r.InterestPayment);
            }

            return View(vm);
        }

        // Trang Dịch vụ 3S & Đặt hẹn bảo dưỡng
        [HttpGet]
        public async Task<IActionResult> Services(string? carModel)
        {
            ViewBag.Cars = await _db.Cars.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
            var model = new ServiceBooking
            {
                CarModel = carModel ?? "VinFast VF 8 Plus AWD 2026",
                AppointmentDate = DateTime.Today.AddDays(1)
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookService(ServiceBooking model)
        {
            model.ServiceCode = $"SV-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(100, 999)}";
            model.CreatedAt = DateTime.Now;
            model.Status = "Pending";

            ModelState.Remove(nameof(ServiceBooking.ServiceCode));
            if (!ModelState.IsValid)
            {
                ViewBag.Cars = await _db.Cars.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
                return View("Services", model);
            }

            _db.ServiceBookings.Add(model);
            await _db.SaveChangesAsync();

            var emailLog = await _emailService.SendServiceBookingConfirmationAsync(model);
            TempData["SuccessMessage"] = $"Đặt lịch dịch vụ thành công! Mã phiếu hẹn: {model.ServiceCode}. Hệ thống đã tự động gửi Email xác nhận tới {model.CustomerEmail}.";
            TempData["LastEmailId"] = emailLog.Id;

            return RedirectToAction(nameof(Services));
        }

        // Trang Tin tức & Sự kiện
        public async Task<IActionResult> News(string? category, string? search, int page = 1, int pageSize = 3)
        {
            var query = _db.NewsArticles.Where(n => n.IsPublished).AsQueryable();

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(n => n.Category == category);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(n => n.Title.Contains(search) || n.Summary.Contains(search));
            }

            ViewBag.SelectedCategory = category;
            ViewBag.Search = search;
            ViewBag.Categories = await _db.NewsArticles
                .Where(n => n.IsPublished)
                .Select(n => n.Category)
                .Distinct()
                .ToListAsync();

            var allArticles = await query.OrderByDescending(n => n.PublishedAt).ToListAsync();
            int safePageSize = pageSize <= 0 ? 3 : pageSize;
            int totalItems = allArticles.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalItems / safePageSize));
            int safePage = Math.Clamp(page, 1, totalPages);

            var pagedArticles = allArticles
                .Skip((safePage - 1) * safePageSize)
                .Take(safePageSize)
                .ToList();

            ViewBag.Pagination = new AdminPaginationViewModel
            {
                ActionName = nameof(News),
                ControllerName = "Home",
                CurrentPage = safePage,
                PageSize = safePageSize,
                TotalItems = totalItems,
                RouteValues = new Dictionary<string, string?>
                {
                    ["category"] = category,
                    ["search"] = search
                }
            };

            return View(pagedArticles);
        }

        public async Task<IActionResult> NewsDetail(int id)
        {
            var article = await _db.NewsArticles.FirstOrDefaultAsync(n => n.Id == id && n.IsPublished);
            if (article == null) return NotFound();

            article.ViewCount++;
            await _db.SaveChangesAsync();

            ViewBag.RelatedNews = await _db.NewsArticles
                .Where(n => n.IsPublished && n.Id != article.Id)
                .OrderByDescending(n => n.PublishedAt)
                .Take(3)
                .ToListAsync();

            return View(article);
        }

        // Trang Câu hỏi thường gặp (FAQ)
        public async Task<IActionResult> Faq()
        {
            var faqs = await _db.FaqItems
                .Where(f => f.IsActive)
                .OrderBy(f => f.Category)
                .ThenBy(f => f.DisplayOrder)
                .ToListAsync();

            return View(faqs);
        }

        // Trang Liên hệ & Gửi yêu cầu tư vấn
        [HttpGet]
        public async Task<IActionResult> Contact(int? carId)
        {
            ViewBag.Cars = await _db.Cars.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
            ViewBag.Settings = await _db.SiteSettings.ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue);

            var model = new ContactMessage
            {
                InterestedCarId = carId
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Cars = await _db.Cars.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
                ViewBag.Settings = await _db.SiteSettings.ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue);
                return View(model);
            }

            model.CreatedAt = DateTime.Now;
            model.Status = "New";
            _db.ContactMessages.Add(model);
            await _db.SaveChangesAsync();

            var emailLog = await _emailService.SendContactConfirmationAsync(model);
            TempData["SuccessMessage"] = $"Cảm ơn {model.FullName}! Yêu cầu tư vấn của bạn đã được ghi nhận và hệ thống đã gửi Email xác nhận tự động tới {model.Email}.";
            TempData["LastEmailId"] = emailLog.Id;

            return RedirectToAction(nameof(Contact));
        }

        // API Chat trực tuyến với Chuyên viên Tư vấn Showroom 3S (kết nối dữ liệu xe thật trong SQL Server)
        [HttpPost]
        public async Task<IActionResult> LiveChatConsult([FromBody] LiveChatRequest req)
        {
            string msg = (req?.Message ?? "").Trim();
            if (string.IsNullOrWhiteSpace(msg))
            {
                return Json(new
                {
                    reply = "Dạ anh/chị cần em tư vấn mẫu xe nào, tính giá lăn bánh hay hỗ trợ thủ tục trả góp ạ?",
                    cars = Array.Empty<object>()
                });
            }

            string lower = msg.ToLowerInvariant();
            var activeCars = await _db.Cars
                .Include(c => c.Category)
                .Where(c => c.IsActive)
                .ToListAsync();

            var suggestedCars = new List<Car>();
            string replyText;

            if (lower.Contains("trả góp") || lower.Contains("vay") || lower.Contains("ngân hàng") || lower.Contains("lãi suất"))
            {
                replyText = "Dạ hiện tại AutoPro Showroom 3S hỗ trợ **vay trả góp lên đến 80% - 85% giá trị xe**, thời gian vay tối đa **8 năm (96 tháng)** với lãi suất ưu đãi chỉ từ **7.9% - 8.5%/năm**, duyệt hồ sơ nhanh trong 24h. Anh/chị có thể bấm vào công cụ **Tính phí lăn bánh & Trả góp** hoặc để lại SĐT để em gửi bảng tính chi tiết từng tháng ạ!";
                suggestedCars = activeCars.Where(c => c.IsFeatured).Take(2).ToList();
            }
            else if (lower.Contains("lái thử") || lower.Contains("test drive") || lower.Contains("trải nghiệm"))
            {
                replyText = "Dạ Showroom em có sẵn xe lái thử đủ các dòng VinFast, Mercedes-Benz, BMW, Toyota, Mazda... hỗ trợ **mang xe tới tận nhà hoàn toàn miễn phí**. Anh/chị có thể đặt lịch ngay tại trang <a href='/TestDrives' class='fw-bold text-danger'>Đăng ký lái thử</a> hoặc nhắn SĐT tại đây để em xếp lịch ngay hôm nay ạ!";
                suggestedCars = activeCars.Where(c => c.IsBestSeller).Take(2).ToList();
            }
            else if (lower.Contains("đặt cọc") || lower.Contains("stripe") || lower.Contains("thanh toán") || lower.Contains("hợp đồng"))
            {
                replyText = "Dạ khi đặt cọc trực tuyến trên Website qua cổng quốc tế **Stripe Checkout (Visa/Mastercard)**, hệ thống sẽ **cấp ngay Hợp đồng Đặt cọc Điện tử có đóng dấu đỏ pháp nhân Showroom 3S** và giữ suất giao xe sớm nhất. Tiền cọc được bảo lưu và hoàn trả 100% nếu anh/chị thay đổi kế hoạch ạ!";
            }
            else if (lower.Contains("bảo dưỡng") || lower.Contains("dịch vụ") || lower.Contains("sửa chữa") || lower.Contains("3s"))
            {
                replyText = "Dạ Xưởng Dịch vụ 3S AutoPro làm việc từ **07:30 - 18:00 tất cả các ngày trong tuần**. Anh/chị có thể đặt lịch hẹn trước tại mục <a href='/Home/Services' class='fw-bold text-danger'>Dịch vụ 3S</a> để được ưu tiên khoang sửa chữa nhanh không phải chờ đợi ạ!";
            }
            else if (lower.Contains("dưới 1") || lower.Contains("1 tỷ") || lower.Contains("1.5 tỷ") || lower.Contains("1,5 tỷ") || lower.Contains("giá rẻ") || lower.Contains("tiết kiệm"))
            {
                suggestedCars = activeCars
                    .Where(c => c.EffectivePrice <= 1550000000m)
                    .OrderBy(c => c.EffectivePrice)
                    .Take(3)
                    .ToList();
                replyText = $"Dạ trong tầm ngân sách **dưới 1,5 tỷ VNĐ**, em xin gửi anh/chị {suggestedCars.Count} mẫu xe chính hãng đang có ưu đãi tiền mặt và tặng gói phụ kiện tốt nhất tại Showroom ạ:";
            }
            else if (lower.Contains("điện") || lower.Contains("ev") || lower.Contains("vinfast") || lower.Contains("vf"))
            {
                suggestedCars = activeCars
                    .Where(c => c.FuelType.Contains("Điện", StringComparison.OrdinalIgnoreCase) || c.Brand.Contains("VinFast", StringComparison.OrdinalIgnoreCase))
                    .Take(3)
                    .ToList();
                replyText = "Dạ các dòng **Xe Ô tô Điện (EV)** hiện đang được **miễn 100% lệ phí trước bạ (0%)** nên chi phí lăn bánh cực kỳ tiết kiệm. Em gửi anh/chị các mẫu xe điện nổi bật sẵn xe giao ngay tại Showroom:";
            }
            else if (lower.Contains("7 chỗ") || lower.Contains("gia đình") || lower.Contains("suv") || lower.Contains("gầm cao"))
            {
                suggestedCars = activeCars
                    .Where(c => c.Seats >= 7 || (c.Category != null && c.Category.Name.Contains("SUV", StringComparison.OrdinalIgnoreCase)))
                    .Take(3)
                    .ToList();
                replyText = "Dạ nếu anh/chị tìm xe **gầm cao SUV / 7 chỗ rộng rãi cho gia đình**, đây là 3 mẫu xe được khách hàng đánh giá cao nhất về độ êm ái và an toàn chủ động ADAS:";
            }
            else
            {
                // Tìm theo tên hãng hoặc tên xe trong câu hỏi của khách
                suggestedCars = activeCars
                    .Where(c =>
                        lower.Contains(c.Brand.ToLowerInvariant()) ||
                        c.Name.ToLowerInvariant().Split(' ').Any(tok => tok.Length >= 3 && lower.Contains(tok)))
                    .Take(3)
                    .ToList();

                if (suggestedCars.Any())
                {
                    replyText = $"Dạ em tìm thấy **{suggestedCars.Count} mẫu xe chính hãng** khớp với nhu cầu của anh/chị đang có sẵn tại AutoPro Showroom 3S. Anh/chị bấm vào xe để xem thông số hoặc tính giá lăn bánh nhé:";
                }
                else
                {
                    suggestedCars = activeCars.Where(c => c.IsFeatured || c.IsBestSeller).Take(2).ToList();
                    replyText = "Dạ em đã ghi nhận câu hỏi của anh/chị! Hiện tại Showroom đang có ưu đãi đặc biệt cho các dòng xe chủ lực dưới đây. Nếu cần tư vấn chuyên sâu 1-1, anh/chị bấm nút **Gửi SĐT cho Tư vấn viên** bên dưới để em gọi lại ngay trong 2 phút nhé ạ!";
                }
            }

            var carCards = suggestedCars.Select(c => new
            {
                id = c.Id,
                name = c.Name,
                brand = c.Brand,
                price = $"{c.EffectivePrice:N0} VNĐ",
                thumbnail = c.ThumbnailUrl,
                fuel = c.FuelType,
                seats = $"{c.Seats} chỗ"
            });

            return Json(new
            {
                reply = replyText,
                cars = carCards
            });
        }

        // Lưu yêu cầu kết nối trực tiếp với Nhân viên tư vấn từ cửa sổ Chat vào bảng ContactMessages (SQL Server)
        [HttpPost]
        public async Task<IActionResult> SendLiveChatLead([FromBody] LiveChatLeadRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.FullName) || string.IsNullOrWhiteSpace(req.Phone))
            {
                return Json(new { success = false, message = "Vui lòng nhập Họ tên và Số điện thoại để nhân viên liên hệ." });
            }

            var contact = new ContactMessage
            {
                FullName = req.FullName.Trim(),
                Phone = req.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(req.Email) ? "khachhang.livechat@autopro.vn" : req.Email.Trim(),
                Subject = "[Live Chat Trực Tuyến] Yêu cầu chuyên viên tư vấn hỗ trợ",
                Message = string.IsNullOrWhiteSpace(req.Note)
                    ? "Khách hàng yêu cầu nhân viên kinh doanh gọi lại tư vấn trực tiếp từ cửa sổ Live Chat."
                    : req.Note.Trim(),
                Status = "New",
                CreatedAt = DateTime.Now
            };

            _db.ContactMessages.Add(contact);
            await _db.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(req.Email) && req.Email.Contains('@'))
            {
                await _emailService.SendContactConfirmationAsync(contact);
            }

            return Json(new
            {
                success = true,
                message = $"Cảm ơn {contact.FullName}! Chuyên viên Nguyễn Minh Quân đã nhận được SĐT {contact.Phone} và sẽ liên hệ lại với anh/chị trong ít phút."
            });
        }

        public IActionResult Privacy()
        {
            return RedirectToAction(nameof(Faq));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
