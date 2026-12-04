using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanXe.Data;
using WebsiteBanXe.Models;

namespace WebsiteBanXe.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AccountController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Login(string? returnUrl = null, bool switchAccount = false)
        {
            if (switchAccount && User.Identity?.IsAuthenticated == true)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
            else if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }
                return RedirectToAction("Index", "Home");
            }
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _db.Users.FirstOrDefaultAsync(u =>
                u.Email.ToLower() == model.Email.Trim().ToLower() &&
                u.PasswordHash == model.Password &&
                u.IsActive);

            if (user == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không chính xác, hoặc tài khoản đã bị khóa.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.MobilePhone, user.Phone),
                new(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = model.RememberMe });

            TempData["SuccessMessage"] = $"Xin chào {user.FullName}! Bạn đã đăng nhập thành công.";

            if (user.Role == "Admin")
            {
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }
                return RedirectToAction("Index", "Admin");
            }

            // Khách hàng (Customer) tuyệt đối không được chuyển hướng vào /Admin
            if (!string.IsNullOrEmpty(model.ReturnUrl) &&
                Url.IsLocalUrl(model.ReturnUrl) &&
                !model.ReturnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool exists = await _db.Users.AnyAsync(u => u.Email.ToLower() == model.Email.Trim().ToLower());
            if (exists)
            {
                ModelState.AddModelError("Email", "Địa chỉ Email này đã được đăng ký trên hệ thống.");
                return View(model);
            }

            var newUser = new AppUser
            {
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim().ToLower(),
                Phone = model.Phone.Trim(),
                PasswordHash = model.Password,
                Address = model.Address,
                Role = "Customer",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _db.Users.Add(newUser);
            await _db.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, newUser.Id.ToString()),
                new(ClaimTypes.Name, newUser.FullName),
                new(ClaimTypes.Email, newUser.Email),
                new(ClaimTypes.MobilePhone, newUser.Phone),
                new(ClaimTypes.Role, newUser.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            TempData["SuccessMessage"] = "Đăng ký tài khoản khách hàng thành công!";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        // Hồ sơ khách hàng & Quản lý My Garage (/Account/Profile)
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile(string tab = "orders")
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            string email = user.Email.Trim().ToLower();
            string phone = user.Phone.Trim();

            var orders = await _db.CarOrders
                .Include(o => o.Car)
                .Where(o => o.UserId == user.Id || o.CustomerEmail.ToLower() == email || o.CustomerPhone == phone)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var testDrives = await _db.TestDriveBookings
                .Include(t => t.Car)
                .Where(t => t.UserId == user.Id || t.CustomerEmail.ToLower() == email || t.CustomerPhone == phone)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            var services = await _db.ServiceBookings
                .Where(s => s.CustomerEmail.ToLower() == email || s.CustomerPhone == phone)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            var vm = new CustomerProfileViewModel
            {
                User = user,
                ActiveTab = string.IsNullOrWhiteSpace(tab) ? "orders" : tab.ToLower(),
                Orders = orders,
                TestDrives = testDrives,
                ServiceBookings = services
            };

            return View(vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(string fullName, string phone, string? address)
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ Họ tên và Số điện thoại liên hệ.";
                return RedirectToAction(nameof(Profile), new { tab = "settings" });
            }

            user.FullName = fullName.Trim();
            user.Phone = phone.Trim();
            user.Address = address?.Trim();
            await _db.SaveChangesAsync();

            // Cập nhật lại Claims trong Cookie để thanh điều hướng hiển thị tên mới tức thì
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.MobilePhone, user.Phone),
                new(ClaimTypes.Role, user.Role)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            TempData["SuccessMessage"] = "Đã cập nhật thông tin hồ sơ cá nhân thành công!";
            return RedirectToAction(nameof(Profile), new { tab = "settings" });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            if (string.IsNullOrWhiteSpace(currentPassword) || user.PasswordHash != currentPassword)
            {
                TempData["ErrorMessage"] = "Mật khẩu hiện tại không chính xác.";
                return RedirectToAction(nameof(Profile), new { tab = "settings" });
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                TempData["ErrorMessage"] = "Mật khẩu mới phải có tối thiểu 6 ký tự.";
                return RedirectToAction(nameof(Profile), new { tab = "settings" });
            }

            if (newPassword != confirmPassword)
            {
                TempData["ErrorMessage"] = "Mật khẩu xác nhận không khớp với mật khẩu mới.";
                return RedirectToAction(nameof(Profile), new { tab = "settings" });
            }

            user.PasswordHash = newPassword;
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đổi mật khẩu bảo mật tài khoản thành công!";
            return RedirectToAction(nameof(Profile), new { tab = "settings" });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelTestDrive(int id)
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return RedirectToAction(nameof(Login));

            var item = await _db.TestDriveBookings.FirstOrDefaultAsync(t =>
                t.Id == id && (t.UserId == user.Id || t.CustomerEmail == user.Email || t.CustomerPhone == user.Phone));

            if (item != null && item.Status == "Pending")
            {
                item.Status = "Cancelled";
                item.AdminNote = "Khách hàng chủ động hủy lịch hẹn trên My Garage.";
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã hủy lịch hẹn lái thử #{item.BookingCode}.";
            }

            return RedirectToAction(nameof(Profile), new { tab = "testdrives" });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelServiceBooking(int id)
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return RedirectToAction(nameof(Login));

            var item = await _db.ServiceBookings.FirstOrDefaultAsync(s =>
                s.Id == id && (s.CustomerEmail == user.Email || s.CustomerPhone == user.Phone));

            if (item != null && item.Status == "Pending")
            {
                item.Status = "Cancelled";
                item.AdminNote = "Khách hàng chủ động hủy lịch bảo dưỡng trên My Garage.";
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã hủy lịch hẹn dịch vụ #{item.ServiceCode}.";
            }

            return RedirectToAction(nameof(Profile), new { tab = "services" });
        }

        private async Task<AppUser?> GetCurrentUserAsync()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idStr, out int userId))
            {
                var byId = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
                if (byId != null) return byId;
            }

            var email = User.FindFirstValue(ClaimTypes.Email);
            if (!string.IsNullOrWhiteSpace(email))
            {
                return await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            }

            return null;
        }
    }
}

