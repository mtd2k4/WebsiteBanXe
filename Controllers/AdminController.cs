using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanXe.Data;
using WebsiteBanXe.Models;
using WebsiteBanXe.Services;

namespace WebsiteBanXe.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly EmailService _emailService;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext db, EmailService emailService, IWebHostEnvironment env)
        {
            _db = db;
            _emailService = emailService;
            _env = env;
        }

        // 1. TỔNG QUAN HỆ THỐNG (/Admin)
        public async Task<IActionResult> Index()
        {
            var vm = new AdminDashboardViewModel
            {
                TotalCars = await _db.Cars.CountAsync(),
                TotalCategories = await _db.Categories.CountAsync(),
                TotalOrders = await _db.CarOrders.CountAsync(),
                PaidDepositOrders = await _db.CarOrders.CountAsync(o => o.PaymentStatus == "Paid"),
                ConsultationOrders = await _db.CarOrders.CountAsync(o => o.OrderType == "ConsultationOnly"),
                TotalDepositRevenue = await _db.CarOrders.Where(o => o.PaymentStatus == "Paid").SumAsync(o => (decimal?)o.DepositAmount) ?? 0,
                TotalCompletedOrderValue = await _db.CarOrders.Where(o => o.OrderStatus != "Cancelled").SumAsync(o => (decimal?)o.CarPrice) ?? 0,
                PendingTestDrives = await _db.TestDriveBookings.CountAsync(t => t.Status == "Pending"),
                PendingServiceBookings = await _db.ServiceBookings.CountAsync(s => s.Status == "Pending"),
                UnreadContacts = await _db.ContactMessages.CountAsync(c => c.Status == "New"),
                TotalEmailSent = await _db.EmailLogs.CountAsync(),
                TotalCustomers = await _db.Users.CountAsync(u => u.Role == "Customer"),
                RecentOrders = await _db.CarOrders.Include(o => o.Car).OrderByDescending(o => o.CreatedAt).Take(6).ToListAsync(),
                UpcomingTestDrives = await _db.TestDriveBookings.Include(t => t.Car).OrderByDescending(t => t.CreatedAt).Take(5).ToListAsync(),
                UpcomingServices = await _db.ServiceBookings.OrderByDescending(s => s.CreatedAt).Take(5).ToListAsync(),
                RecentEmails = await _db.EmailLogs.OrderByDescending(e => e.SentAt).Take(5).ToListAsync()
            };

            return View(vm);
        }

        // 2. QUẢN LÝ DANH MỤC XE (/Admin/Categories)
        public async Task<IActionResult> Categories(int page = 1, int pageSize = 5)
        {
            var allCategories = await _db.Categories
                .Include(c => c.Cars)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            ViewBag.TotalCarsInCats = allCategories.Sum(c => c.Cars.Count);
            ViewBag.TotalCategoriesCount = allCategories.Count;

            var (paged, pagination) = PaginateList(allCategories, nameof(Categories), page, pageSize, new());
            ViewBag.Pagination = pagination;
            return View(paged);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveCategory(Category model)
        {
            if (string.IsNullOrWhiteSpace(model.Slug))
            {
                model.Slug = GenerateSlug(model.Name);
            }

            if (model.Id == 0)
            {
                model.CreatedAt = DateTime.Now;
                _db.Categories.Add(model);
                TempData["AdminMessage"] = $"Đã thêm danh mục xe '{model.Name}' thành công.";
            }
            else
            {
                var existing = await _db.Categories.FindAsync(model.Id);
                if (existing != null)
                {
                    existing.Name = model.Name;
                    existing.Slug = string.IsNullOrWhiteSpace(model.Slug) ? GenerateSlug(model.Name) : model.Slug;
                    existing.Description = model.Description;
                    existing.IconClass = model.IconClass;
                    existing.DisplayOrder = model.DisplayOrder;
                    existing.IsActive = model.IsActive;
                    TempData["AdminMessage"] = $"Đã cập nhật danh mục '{model.Name}'.";
                }
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var cat = await _db.Categories.Include(c => c.Cars).FirstOrDefaultAsync(c => c.Id == id);
            if (cat != null)
            {
                if (cat.Cars.Any())
                {
                    TempData["AdminError"] = $"Không thể xóa danh mục '{cat.Name}' vì đang có {cat.Cars.Count} xe thuộc danh mục này.";
                }
                else
                {
                    _db.Categories.Remove(cat);
                    await _db.SaveChangesAsync();
                    TempData["AdminMessage"] = $"Đã xóa danh mục '{cat.Name}'.";
                }
            }
            return RedirectToAction(nameof(Categories));
        }

        // 3. QUẢN LÝ XE Ô TÔ & HÌNH ẢNH THUMBNAIL / BANNER / GALLERY (/Admin/Cars)
        public async Task<IActionResult> Cars(string? search, int? categoryId, int page = 1, int pageSize = 5)
        {
            var query = _db.Cars
                .Include(c => c.Category)
                .Include(c => c.GalleryImages)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Name.Contains(search) || c.Brand.Contains(search));
            }
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(c => c.CategoryId == categoryId.Value);
            }

            ViewBag.Categories = await _db.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();
            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;

            var allCars = await query.OrderByDescending(c => c.Id).ToListAsync();
            ViewBag.TotalCarsCount = allCars.Count;
            ViewBag.TotalStock = allCars.Sum(c => c.StockQuantity);
            ViewBag.EvHybridCount = allCars.Count(c => c.FuelType.Contains("Điện") || c.FuelType.Contains("Hybrid"));
            ViewBag.FeaturedCount = allCars.Count(c => c.IsFeatured);

            var (paged, pagination) = PaginateList(allCars, nameof(Cars), page, pageSize, new Dictionary<string, string?>
            {
                ["search"] = search,
                ["categoryId"] = categoryId?.ToString()
            });
            ViewBag.Pagination = pagination;

            return View(paged);
        }

        [HttpGet]
        public async Task<IActionResult> CarForm(int? id)
        {
            ViewBag.Categories = await _db.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();

            if (id.HasValue && id.Value > 0)
            {
                var car = await _db.Cars
                    .Include(c => c.GalleryImages.OrderBy(g => g.DisplayOrder))
                    .FirstOrDefaultAsync(c => c.Id == id.Value);
                if (car == null) return NotFound();
                return View(car);
            }

            return View(new Car
            {
                Year = 2026,
                Seats = 5,
                StockQuantity = 5,
                DepositAmount = 20000000,
                IsActive = true,
                IsFeatured = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveCar(Car model, IFormFile? thumbnailFile, IFormFile? bannerFile, List<IFormFile>? galleryFiles, string? newGalleryUrls)
        {
            if (string.IsNullOrWhiteSpace(model.Slug))
            {
                model.Slug = GenerateSlug($"{model.Name}-{model.Year}");
            }

            if (thumbnailFile != null && thumbnailFile.Length > 0)
            {
                model.ThumbnailUrl = await SaveUploadFileAsync(thumbnailFile);
            }

            if (bannerFile != null && bannerFile.Length > 0)
            {
                model.BannerUrl = await SaveUploadFileAsync(bannerFile);
            }
            else if (string.IsNullOrWhiteSpace(model.BannerUrl) && !string.IsNullOrWhiteSpace(model.ThumbnailUrl))
            {
                model.BannerUrl = model.ThumbnailUrl;
            }

            Car targetCar;
            if (model.Id == 0)
            {
                model.CreatedAt = DateTime.Now;
                _db.Cars.Add(model);
                await _db.SaveChangesAsync();
                targetCar = model;
                TempData["AdminMessage"] = $"Đã thêm dòng xe mới '{model.Name}' thành công.";
            }
            else
            {
                var existing = await _db.Cars.FindAsync(model.Id);
                if (existing == null) return NotFound();

                existing.Name = model.Name;
                existing.Slug = model.Slug;
                existing.Brand = model.Brand;
                existing.ModelCode = model.ModelCode;
                existing.Year = model.Year;
                existing.Condition = model.Condition;
                existing.CategoryId = model.CategoryId;
                existing.Price = model.Price;
                existing.DiscountPrice = model.DiscountPrice;
                existing.DepositAmount = model.DepositAmount;
                if (!string.IsNullOrWhiteSpace(model.ThumbnailUrl)) existing.ThumbnailUrl = model.ThumbnailUrl;
                if (!string.IsNullOrWhiteSpace(model.BannerUrl)) existing.BannerUrl = model.BannerUrl;
                existing.FuelType = model.FuelType;
                existing.Transmission = model.Transmission;
                existing.DriveType = model.DriveType;
                existing.Engine = model.Engine;
                existing.HorsePower = model.HorsePower;
                existing.Torque = model.Torque;
                existing.FuelConsumption = model.FuelConsumption;
                existing.Dimensions = model.Dimensions;
                existing.Wheelbase = model.Wheelbase;
                existing.GroundClearance = model.GroundClearance;
                existing.Seats = model.Seats;
                existing.ExteriorColors = model.ExteriorColors;
                existing.InteriorColors = model.InteriorColors;
                existing.SafetyFeatures = model.SafetyFeatures;
                existing.ComfortFeatures = model.ComfortFeatures;
                existing.ShortDescription = model.ShortDescription;
                existing.Description = model.Description;
                existing.StockQuantity = model.StockQuantity;
                existing.IsFeatured = model.IsFeatured;
                existing.IsBestSeller = model.IsBestSeller;
                existing.IsNewArrival = model.IsNewArrival;
                existing.IsActive = model.IsActive;

                await _db.SaveChangesAsync();
                targetCar = existing;
                TempData["AdminMessage"] = $"Đã cập nhật thông tin xe '{model.Name}'.";
            }

            // Lưu các ảnh Gallery được upload
            if (galleryFiles != null && galleryFiles.Any())
            {
                int order = await _db.CarImages.CountAsync(g => g.CarId == targetCar.Id) + 1;
                foreach (var file in galleryFiles.Where(f => f.Length > 0))
                {
                    string uploadedUrl = await SaveUploadFileAsync(file);
                    _db.CarImages.Add(new CarImage
                    {
                        CarId = targetCar.Id,
                        ImageUrl = uploadedUrl,
                        Caption = $"Hình ảnh chi tiết {targetCar.Name}",
                        ImageType = "Chi tiết",
                        DisplayOrder = order++
                    });
                }
                await _db.SaveChangesAsync();
            }

            // Lưu các URL ảnh Gallery nhập thêm (mỗi dòng 1 link)
            if (!string.IsNullOrWhiteSpace(newGalleryUrls))
            {
                int order = await _db.CarImages.CountAsync(g => g.CarId == targetCar.Id) + 1;
                var urls = newGalleryUrls.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var rawUrl in urls)
                {
                    if (!string.IsNullOrWhiteSpace(rawUrl))
                    {
                        _db.CarImages.Add(new CarImage
                        {
                            CarId = targetCar.Id,
                            ImageUrl = rawUrl.Trim(),
                            Caption = $"Hình ảnh bộ sưu tập {targetCar.Name}",
                            ImageType = "Ngoại thất",
                            DisplayOrder = order++
                        });
                    }
                }
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Cars));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCarImage(int imageId, int carId)
        {
            var img = await _db.CarImages.FindAsync(imageId);
            if (img != null)
            {
                _db.CarImages.Remove(img);
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = "Đã xóa ảnh khỏi bộ sưu tập Gallery.";
            }
            return RedirectToAction(nameof(CarForm), new { id = carId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCar(int id)
        {
            var car = await _db.Cars
                .Include(c => c.Orders)
                .Include(c => c.TestDrives)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (car != null)
            {
                if (car.Orders.Any() || car.TestDrives.Any())
                {
                    car.IsActive = false;
                    await _db.SaveChangesAsync();
                    TempData["AdminMessage"] = $"Xe '{car.Name}' đã có lịch sử đơn hàng/lái thử nên đã được chuyển sang trạng thái Ẩn.";
                }
                else
                {
                    _db.Cars.Remove(car);
                    await _db.SaveChangesAsync();
                    TempData["AdminMessage"] = $"Đã xóa hoàn toàn xe '{car.Name}'.";
                }
            }
            return RedirectToAction(nameof(Cars));
        }

        // 4. QUẢN LÝ ĐƠN HÀNG & STRIPE WEBHOOK (/Admin/Orders)
        public async Task<IActionResult> Orders(string? status, string? orderType, int page = 1, int pageSize = 5)
        {
            var query = _db.CarOrders
                .Include(o => o.Car)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.OrderStatus == status);
            }
            if (!string.IsNullOrWhiteSpace(orderType))
            {
                query = query.Where(o => o.OrderType == orderType);
            }

            ViewBag.Status = status;
            ViewBag.OrderType = orderType;

            var allOrders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
            ViewBag.TotalOrdersCount = allOrders.Count;
            ViewBag.PaidCount = allOrders.Count(o => o.PaymentStatus == "Paid");
            ViewBag.CompletedCount = allOrders.Count(o => o.OrderStatus == "Completed");
            ViewBag.TotalDeposits = allOrders.Where(o => o.PaymentStatus == "Paid").Sum(o => o.DepositAmount);

            var (paged, pagination) = PaginateList(allOrders, nameof(Orders), page, pageSize, new Dictionary<string, string?>
            {
                ["status"] = status,
                ["orderType"] = orderType
            });
            ViewBag.Pagination = pagination;

            return View(paged);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int id, string orderStatus, string paymentStatus, string? adminNote)
        {
            var order = await _db.CarOrders.Include(o => o.Car).FirstOrDefaultAsync(o => o.Id == id);
            if (order != null)
            {
                order.OrderStatus = orderStatus;
                order.PaymentStatus = paymentStatus;
                order.AdminNote = adminNote;
                order.UpdatedAt = DateTime.Now;
                await _db.SaveChangesAsync();

                if (order.Car != null)
                {
                    await _emailService.SendOrderConfirmationAsync(order, order.Car, paymentStatus == "Paid");
                }

                TempData["AdminMessage"] = $"Đã cập nhật đơn hàng #{order.OrderCode} và gửi Email thông báo tự động cho khách hàng.";
            }
            return RedirectToAction(nameof(Orders));
        }

        // 5. QUẢN LÝ ĐĂNG KÝ LÁI THỬ (/Admin/TestDrives)
        public async Task<IActionResult> TestDrives(string? status, int page = 1, int pageSize = 5)
        {
            var query = _db.TestDriveBookings.Include(t => t.Car).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(t => t.Status == status);
            }
            ViewBag.Status = status;
            var allItems = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
            ViewBag.TotalTestDrivesCount = allItems.Count;

            var (paged, pagination) = PaginateList(allItems, nameof(TestDrives), page, pageSize, new Dictionary<string, string?>
            {
                ["status"] = status
            });
            ViewBag.Pagination = pagination;
            return View(paged);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTestDrive(int id, string status, string? adminNote)
        {
            var item = await _db.TestDriveBookings.Include(t => t.Car).FirstOrDefaultAsync(t => t.Id == id);
            if (item != null)
            {
                item.Status = status;
                item.AdminNote = adminNote;
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = $"Đã cập nhật trạng thái lịch lái thử #{item.BookingCode} thành '{status}'.";
            }
            return RedirectToAction(nameof(TestDrives));
        }

        // 6. QUẢN LÝ ĐẶT HẸN DỊCH VỤ (/Admin/ServiceBookings)
        public async Task<IActionResult> ServiceBookings(string? status, int page = 1, int pageSize = 5)
        {
            var query = _db.ServiceBookings.AsQueryable();
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(s => s.Status == status);
            }
            ViewBag.Status = status;
            var allItems = await query.OrderByDescending(s => s.CreatedAt).ToListAsync();
            ViewBag.TotalServiceCount = allItems.Count;
            ViewBag.TotalEstimatedServiceRev = allItems.Where(s => s.Status != "Cancelled").Sum(s => s.EstimatedCost ?? 0);

            var (paged, pagination) = PaginateList(allItems, nameof(ServiceBookings), page, pageSize, new Dictionary<string, string?>
            {
                ["status"] = status
            });
            ViewBag.Pagination = pagination;
            return View(paged);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateServiceBooking(int id, string status, decimal? estimatedCost, string? adminNote)
        {
            var item = await _db.ServiceBookings.FindAsync(id);
            if (item != null)
            {
                item.Status = status;
                item.EstimatedCost = estimatedCost;
                item.AdminNote = adminNote;
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = $"Đã cập nhật phiếu hẹn dịch vụ #{item.ServiceCode}.";
            }
            return RedirectToAction(nameof(ServiceBookings));
        }

        // 7. QUẢN LÝ KHÁCH HÀNG & PHÂN QUYỀN (/Admin/Customers)
        public async Task<IActionResult> Customers(int page = 1, int pageSize = 5)
        {
            var allUsers = await _db.Users
                .Include(u => u.Orders)
                .Include(u => u.TestDrives)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            ViewBag.TotalUsersCount = allUsers.Count;
            ViewBag.AdminCount = allUsers.Count(u => u.Role == "Admin");
            ViewBag.CustomerCount = allUsers.Count(u => u.Role == "Customer");

            var (paged, pagination) = PaginateList(allUsers, nameof(Customers), page, pageSize, new());
            ViewBag.Pagination = pagination;
            return View(paged);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserRole(int id, string role, bool isActive)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null)
            {
                user.Role = role;
                user.IsActive = isActive;
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = $"Đã cập nhật phân quyền cho tài khoản '{user.Email}' ({role}).";
            }
            return RedirectToAction(nameof(Customers));
        }

        // 8. QUẢN LÝ LIÊN HỆ & TƯ VẤN (/Admin/Contacts)
        public async Task<IActionResult> Contacts(int page = 1, int pageSize = 5)
        {
            var allContacts = await _db.ContactMessages
                .Include(c => c.InterestedCar)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            ViewBag.TotalContactsCount = allContacts.Count;
            ViewBag.NewContactsCount = allContacts.Count(c => c.Status == "New");
            ViewBag.RepliedContactsCount = allContacts.Count(c => c.Status == "Replied");

            var (paged, pagination) = PaginateList(allContacts, nameof(Contacts), page, pageSize, new());
            ViewBag.Pagination = pagination;
            return View(paged);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReplyContact(int id, string status, string? adminReply)
        {
            var contact = await _db.ContactMessages.FindAsync(id);
            if (contact != null)
            {
                contact.Status = status;
                contact.AdminReply = adminReply;
                contact.RepliedAt = DateTime.Now;
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = $"Đã cập nhật phản hồi cho khách hàng '{contact.FullName}'.";
            }
            return RedirectToAction(nameof(Contacts));
        }

        // 9. QUẢN LÝ TIN TỨC & FAQ (/Admin/News)
        public async Task<IActionResult> News(int page = 1, int pageSize = 5)
        {
            var allArticles = await _db.NewsArticles.OrderByDescending(n => n.PublishedAt).ToListAsync();
            ViewBag.TotalArticlesCount = allArticles.Count;
            ViewBag.Faqs = await _db.FaqItems.OrderBy(f => f.DisplayOrder).ToListAsync();

            var (paged, pagination) = PaginateList(allArticles, nameof(News), page, pageSize, new());
            ViewBag.Pagination = pagination;
            return View(paged);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveNews(NewsArticle model)
        {
            if (string.IsNullOrWhiteSpace(model.Slug))
            {
                model.Slug = GenerateSlug(model.Title);
            }

            if (model.Id == 0)
            {
                model.PublishedAt = DateTime.Now;
                _db.NewsArticles.Add(model);
                TempData["AdminMessage"] = $"Đã đăng bài viết '{model.Title}'.";
            }
            else
            {
                var existing = await _db.NewsArticles.FindAsync(model.Id);
                if (existing != null)
                {
                    existing.Title = model.Title;
                    existing.Slug = model.Slug;
                    existing.Category = model.Category;
                    existing.Summary = model.Summary;
                    existing.Content = model.Content;
                    existing.ThumbnailUrl = model.ThumbnailUrl;
                    existing.Author = model.Author;
                    existing.IsPublished = model.IsPublished;
                    existing.IsFeatured = model.IsFeatured;
                    TempData["AdminMessage"] = $"Đã cập nhật bài viết '{model.Title}'.";
                }
            }
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(News));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteNews(int id)
        {
            var item = await _db.NewsArticles.FindAsync(id);
            if (item != null)
            {
                _db.NewsArticles.Remove(item);
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = "Đã xóa bài viết tin tức.";
            }
            return RedirectToAction(nameof(News));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveFaq(FaqItem model)
        {
            if (model.Id == 0)
            {
                _db.FaqItems.Add(model);
            }
            else
            {
                var existing = await _db.FaqItems.FindAsync(model.Id);
                if (existing != null)
                {
                    existing.Category = model.Category;
                    existing.Question = model.Question;
                    existing.Answer = model.Answer;
                    existing.DisplayOrder = model.DisplayOrder;
                    existing.IsActive = model.IsActive;
                }
            }
            await _db.SaveChangesAsync();
            TempData["AdminMessage"] = "Đã lưu câu hỏi thường gặp (FAQ).";
            return RedirectToAction(nameof(News));
        }

        // 10. NHẬT KÝ EMAIL TỰ ĐỘNG SMTP (/Admin/EmailLogs)
        public async Task<IActionResult> EmailLogs(int page = 1, int pageSize = 5)
        {
            var allLogs = await _db.EmailLogs.OrderByDescending(e => e.SentAt).ToListAsync();
            ViewBag.TotalEmailsCount = allLogs.Count;

            var (paged, pagination) = PaginateList(allLogs, nameof(EmailLogs), page, pageSize, new());
            ViewBag.Pagination = pagination;
            return View(paged);
        }

        // 11. CẤU HÌNH CHUNG WEBSITE (/Admin/Settings)
        public async Task<IActionResult> Settings()
        {
            var settings = await _db.SiteSettings.OrderBy(s => s.SettingGroup).ThenBy(s => s.Id).ToListAsync();
            return View(settings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveSettings(Dictionary<string, string> values)
        {
            var allSettings = await _db.SiteSettings.ToListAsync();
            foreach (var item in allSettings)
            {
                if (values.TryGetValue(item.SettingKey, out var newVal))
                {
                    item.SettingValue = newVal ?? "";
                    item.UpdatedAt = DateTime.Now;
                }
            }
            await _db.SaveChangesAsync();
            TempData["AdminMessage"] = "Đã lưu cấu hình chung của Website (Site Settings, Stripe, SMTP) thành công!";
            return RedirectToAction(nameof(Settings));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TestSmtp(string testEmail)
        {
            if (string.IsNullOrWhiteSpace(testEmail))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập địa chỉ Email nhận kiểm thử.";
                return RedirectToAction(nameof(Settings));
            }

            var log = await _emailService.SendTestSmtpEmailAsync(testEmail.Trim());
            if (log.StatusMessage != null && log.StatusMessage.StartsWith("Đã gửi thành công", StringComparison.OrdinalIgnoreCase))
            {
                TempData["AdminMessage"] = $"Gửi Email thật qua SMTP tới '{testEmail}' thành công! ({log.StatusMessage})";
            }
            else
            {
                TempData["ErrorMessage"] = $"Chưa gửi được qua SMTP ngoài: {log.StatusMessage}. Vui lòng kiểm tra lại SmtpUser & SmtpPass (Mật khẩu ứng dụng Google 16 ký tự).";
            }
            return RedirectToAction(nameof(Settings));
        }

        // 12. BÁO CÁO DOANH THU & PHÂN TÍCH KINH DOANH (/Admin/RevenueReport)
        public async Task<IActionResult> RevenueReport(
            string? period,
            DateTime? fromDate,
            DateTime? toDate,
            string? brand,
            string? orderType,
            int page = 1,
            int pageSize = 5)
        {
            var vm = await BuildRevenueReportViewModelAsync(period, fromDate, toDate, brand, orderType);
            var (pagedOrders, pagination) = PaginateList(
                vm.FilteredOrders,
                nameof(RevenueReport),
                page,
                pageSize,
                new Dictionary<string, string?>
                {
                    ["period"] = vm.PeriodPreset,
                    ["fromDate"] = vm.FromDate?.ToString("yyyy-MM-dd"),
                    ["toDate"] = vm.ToDate?.ToString("yyyy-MM-dd"),
                    ["brand"] = vm.SelectedBrand,
                    ["orderType"] = vm.SelectedOrderType
                });
            vm.PagedOrders = pagedOrders;
            vm.Pagination = pagination;
            return View(vm);
        }

        private static (List<T> PagedList, AdminPaginationViewModel Pagination) PaginateList<T>(
            List<T> source,
            string actionName,
            int page,
            int pageSize,
            Dictionary<string, string?> routeValues)
        {
            int safePageSize = pageSize <= 0 ? 5 : pageSize;
            int totalItems = source.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalItems / safePageSize));
            int safePage = Math.Clamp(page, 1, totalPages);

            var paged = source
                .Skip((safePage - 1) * safePageSize)
                .Take(safePageSize)
                .ToList();

            var meta = new AdminPaginationViewModel
            {
                ActionName = actionName,
                ControllerName = "Admin",
                CurrentPage = safePage,
                PageSize = safePageSize,
                TotalItems = totalItems,
                RouteValues = routeValues
            };

            return (paged, meta);
        }

        // XUẤT FILE EXCEL / CSV BÁO CÁO DOANH THU (/Admin/ExportRevenueCsv)
        public async Task<IActionResult> ExportRevenueCsv(
            string? period,
            DateTime? fromDate,
            DateTime? toDate,
            string? brand,
            string? orderType)
        {
            var vm = await BuildRevenueReportViewModelAsync(period, fromDate, toDate, brand, orderType);

            var sb = new StringBuilder();
            sb.AppendLine("Mã Đơn Hàng,Ngày Đặt,Khách Hàng,Số Điện Thoại,Mẫu Xe,Hãng Xe,Hình Thức Đặt,Phương Án Thanh Toán,Giá Trị Xe (VNĐ),Giá Lăn Bánh Dự Kiến (VNĐ),Tiền Cọc (VNĐ),TT Thanh Toán Cọc,Trạng Thái Đơn");

            foreach (var o in vm.FilteredOrders)
            {
                string SafeCsv(string? s) => $"\"{(s ?? "").Replace("\"", "\"\"")}\"";
                sb.AppendLine(string.Join(",",
                    SafeCsv(o.OrderCode),
                    SafeCsv(o.CreatedAt.ToString("dd/MM/yyyy HH:mm")),
                    SafeCsv(o.CustomerName),
                    SafeCsv(o.CustomerPhone),
                    SafeCsv(o.Car?.Name),
                    SafeCsv(o.Car?.Brand),
                    SafeCsv(o.OrderType == "StripeDeposit" ? "Đặt cọc Stripe" : "Tư vấn giữ xe"),
                    SafeCsv(o.PaymentPlan == "Installment" ? "Trả góp ngân hàng" : "Trả thẳng 100%"),
                    o.CarPrice,
                    o.EstimatedRollingPrice,
                    o.DepositAmount,
                    SafeCsv(o.PaymentStatus),
                    SafeCsv(o.OrderStatus)));
            }

            var preamble = Encoding.UTF8.GetPreamble();
            var body = Encoding.UTF8.GetBytes(sb.ToString());
            var bytes = new byte[preamble.Length + body.Length];
            Buffer.BlockCopy(preamble, 0, bytes, 0, preamble.Length);
            Buffer.BlockCopy(body, 0, bytes, preamble.Length, body.Length);

            string fileName = $"BaoCaoDoanhThu_AutoPro_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            return File(bytes, "text/csv; charset=utf-8", fileName);
        }

        private async Task<AdminRevenueReportViewModel> BuildRevenueReportViewModelAsync(
            string? period,
            DateTime? fromDate,
            DateTime? toDate,
            string? brand,
            string? orderType)
        {
            string activePreset = string.IsNullOrWhiteSpace(period) ? "all" : period;
            DateTime today = DateTime.Today;

            if (!fromDate.HasValue && !toDate.HasValue && activePreset != "all")
            {
                switch (activePreset)
                {
                    case "month":
                        fromDate = new DateTime(today.Year, today.Month, 1);
                        toDate = today;
                        break;
                    case "3months":
                        fromDate = today.AddMonths(-3);
                        toDate = today;
                        break;
                    case "6months":
                        fromDate = today.AddMonths(-6);
                        toDate = today;
                        break;
                    case "year":
                        fromDate = new DateTime(today.Year, 1, 1);
                        toDate = today;
                        break;
                }
            }

            var ordersQuery = _db.CarOrders
                .Include(o => o.Car)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                var start = fromDate.Value.Date;
                ordersQuery = ordersQuery.Where(o => o.CreatedAt >= start);
            }
            if (toDate.HasValue)
            {
                var end = toDate.Value.Date.AddDays(1).AddTicks(-1);
                ordersQuery = ordersQuery.Where(o => o.CreatedAt <= end);
            }
            if (!string.IsNullOrWhiteSpace(brand))
            {
                ordersQuery = ordersQuery.Where(o => o.Car != null && o.Car.Brand == brand);
            }
            if (!string.IsNullOrWhiteSpace(orderType))
            {
                ordersQuery = ordersQuery.Where(o => o.OrderType == orderType);
            }

            var filteredOrders = await ordersQuery.OrderByDescending(o => o.CreatedAt).ToListAsync();
            var validOrders = filteredOrders.Where(o => o.OrderStatus != "Cancelled").ToList();

            var servicesQuery = _db.ServiceBookings.Where(s => s.Status != "Cancelled");
            if (fromDate.HasValue)
            {
                servicesQuery = servicesQuery.Where(s => s.CreatedAt >= fromDate.Value.Date);
            }
            if (toDate.HasValue)
            {
                servicesQuery = servicesQuery.Where(s => s.CreatedAt <= toDate.Value.Date.AddDays(1).AddTicks(-1));
            }
            var validServices = await servicesQuery.ToListAsync();

            decimal totalContractValue = validOrders.Sum(o => o.CarPrice);
            decimal totalRollingValue = validOrders.Sum(o => o.EstimatedRollingPrice > 0 ? o.EstimatedRollingPrice : o.CarPrice);
            decimal totalDepositCollected = validOrders.Where(o => o.PaymentStatus == "Paid").Sum(o => o.DepositAmount);
            decimal completedSalesRevenue = validOrders
                .Where(o => o.OrderStatus == "Completed" || o.OrderStatus == "DepositPaid" || o.OrderStatus == "ProcessingDelivery")
                .Sum(o => o.CarPrice);
            decimal serviceRevenue = validServices.Sum(s => s.EstimatedCost ?? 2500000m);

            // Thống kê 6 tháng gần nhất cho biểu đồ xu hướng
            var monthlyList = new List<MonthlyRevenueItem>();
            for (int i = 5; i >= 0; i--)
            {
                var targetMonth = today.AddMonths(-i);
                int y = targetMonth.Year;
                int m = targetMonth.Month;

                var mOrders = validOrders.Where(o => o.CreatedAt.Year == y && o.CreatedAt.Month == m).ToList();
                var mServices = validServices.Where(s => s.CreatedAt.Year == y && s.CreatedAt.Month == m).ToList();

                monthlyList.Add(new MonthlyRevenueItem
                {
                    MonthLabel = $"Tháng {m:00}/{y}",
                    Year = y,
                    Month = m,
                    OrderCount = mOrders.Count,
                    PaidDepositCount = mOrders.Count(o => o.PaymentStatus == "Paid"),
                    ContractRevenue = mOrders.Sum(o => o.CarPrice),
                    DepositRevenue = mOrders.Where(o => o.PaymentStatus == "Paid").Sum(o => o.DepositAmount),
                    ServiceRevenue = mServices.Sum(s => s.EstimatedCost ?? 2500000m)
                });
            }

            // Thống kê theo Hãng xe
            var brandGroups = validOrders
                .Where(o => o.Car != null)
                .GroupBy(o => o.Car!.Brand)
                .Select(g => new BrandRevenueItem
                {
                    Brand = g.Key,
                    OrderCount = g.Count(),
                    PaidDepositCount = g.Count(x => x.PaymentStatus == "Paid"),
                    ContractRevenue = g.Sum(x => x.CarPrice),
                    DepositRevenue = g.Where(x => x.PaymentStatus == "Paid").Sum(x => x.DepositAmount),
                    SharePercentage = totalContractValue > 0
                        ? Math.Round(g.Sum(x => x.CarPrice) * 100m / totalContractValue, 1)
                        : 0
                })
                .OrderByDescending(b => b.ContractRevenue)
                .ToList();

            // Top mẫu xe doanh thu cao nhất
            var topCarGroups = validOrders
                .Where(o => o.Car != null)
                .GroupBy(o => o.Car!)
                .Select(g => new CarModelRevenueItem
                {
                    CarId = g.Key.Id,
                    CarName = g.Key.Name,
                    Brand = g.Key.Brand,
                    ThumbnailUrl = g.Key.ThumbnailUrl,
                    UnitPrice = g.Key.EffectivePrice,
                    OrderCount = g.Count(),
                    PaidDepositCount = g.Count(x => x.PaymentStatus == "Paid"),
                    TotalContractRevenue = g.Sum(x => x.CarPrice),
                    TotalDepositRevenue = g.Where(x => x.PaymentStatus == "Paid").Sum(x => x.DepositAmount)
                })
                .OrderByDescending(c => c.TotalContractRevenue)
                .Take(8)
                .ToList();

            var availableBrands = await _db.Cars
                .Select(c => c.Brand)
                .Distinct()
                .OrderBy(b => b)
                .ToListAsync();

            return new AdminRevenueReportViewModel
            {
                FromDate = fromDate,
                ToDate = toDate,
                SelectedBrand = brand,
                SelectedOrderType = orderType,
                PeriodPreset = activePreset,
                AvailableBrands = availableBrands,
                TotalOrdersCount = filteredOrders.Count,
                ActiveOrdersCount = validOrders.Count,
                CompletedOrdersCount = validOrders.Count(o => o.OrderStatus == "Completed"),
                CancelledOrdersCount = filteredOrders.Count(o => o.OrderStatus == "Cancelled"),
                PaidDepositOrdersCount = validOrders.Count(o => o.PaymentStatus == "Paid"),
                TotalContractValue = totalContractValue,
                TotalRollingValue = totalRollingValue,
                TotalDepositCollected = totalDepositCollected,
                CompletedSalesRevenue = completedSalesRevenue,
                ServiceRevenue = serviceRevenue,
                CompletedServiceCount = validServices.Count,
                AverageOrderValue = validOrders.Any() ? Math.Round(totalContractValue / validOrders.Count, 0) : 0,
                FullPaymentCount = validOrders.Count(o => o.PaymentPlan == "FullPayment"),
                InstallmentCount = validOrders.Count(o => o.PaymentPlan == "Installment"),
                FullPaymentRevenue = validOrders.Where(o => o.PaymentPlan == "FullPayment").Sum(o => o.CarPrice),
                InstallmentRevenue = validOrders.Where(o => o.PaymentPlan == "Installment").Sum(o => o.CarPrice),
                MonthlyRevenues = monthlyList,
                BrandRevenues = brandGroups,
                TopCarRevenues = topCarGroups,
                FilteredOrders = filteredOrders
            };
        }

        private async Task<string> SaveUploadFileAsync(IFormFile file)
        {
            string uploadFolder = Path.Combine(_env.WebRootPath, "uploads", "cars");
            Directory.CreateDirectory(uploadFolder);
            string ext = Path.GetExtension(file.FileName);
            string fileName = $"{Guid.NewGuid():N}{ext}";
            string fullPath = Path.Combine(uploadFolder, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/uploads/cars/{fileName}";
        }

        private static string GenerateSlug(string phrase)
        {
            if (string.IsNullOrWhiteSpace(phrase)) return Guid.NewGuid().ToString("N")[..8];
            string str = phrase.ToLowerInvariant().Replace("đ", "d");
            var normalized = str.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            str = sb.ToString().Normalize(NormalizationForm.FormC);
            str = Regex.Replace(str, @"[^a-z0-9\s-]", "");
            str = Regex.Replace(str, @"\s+", "-").Trim('-');
            return str;
        }
    }
}

