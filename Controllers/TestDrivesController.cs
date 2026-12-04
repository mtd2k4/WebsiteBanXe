using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanXe.Data;
using WebsiteBanXe.Models;
using WebsiteBanXe.Services;

namespace WebsiteBanXe.Controllers
{
    public class TestDrivesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly EmailService _emailService;

        public TestDrivesController(ApplicationDbContext db, EmailService emailService)
        {
            _db = db;
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? carId)
        {
            var cars = await _db.Cars
                .Where(c => c.IsActive)
                .OrderBy(c => c.Brand)
                .ThenBy(c => c.Name)
                .ToListAsync();

            ViewBag.Cars = cars;
            var selectedCar = carId.HasValue
                ? cars.FirstOrDefault(c => c.Id == carId.Value) ?? cars.FirstOrDefault()
                : cars.FirstOrDefault();

            var model = new TestDriveBooking
            {
                CarId = selectedCar?.Id ?? 0,
                PreferredDate = DateTime.Today.AddDays(2),
                PreferredTimeSlot = "09:00 - 10:30 (Buổi sáng)",
                ShowroomLocation = "Showroom AutoPro Việt Trì - Số 168 Đại lộ Hùng Vương, Phú Thọ"
            };

            if (User.Identity?.IsAuthenticated == true)
            {
                model.CustomerName = User.Identity.Name ?? "";
                model.CustomerEmail = User.FindFirstValue(ClaimTypes.Email) ?? "";
                model.CustomerPhone = User.FindFirstValue(ClaimTypes.MobilePhone) ?? "";
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TestDriveBooking model)
        {
            model.BookingCode = $"TD-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(100, 999)}";
            model.CreatedAt = DateTime.Now;
            model.Status = "Pending";

            if (User.Identity?.IsAuthenticated == true &&
                int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int uid))
            {
                model.UserId = uid;
            }

            ModelState.Remove(nameof(TestDriveBooking.BookingCode));
            if (!ModelState.IsValid)
            {
                ViewBag.Cars = await _db.Cars.Where(c => c.IsActive).OrderBy(c => c.Brand).ThenBy(c => c.Name).ToListAsync();
                return View("Index", model);
            }

            _db.TestDriveBookings.Add(model);
            await _db.SaveChangesAsync();

            var car = await _db.Cars.FindAsync(model.CarId);
            if (car != null)
            {
                var emailLog = await _emailService.SendTestDriveConfirmationAsync(model, car);
                TempData["LastEmailId"] = emailLog.Id;
            }

            TempData["SuccessBookingCode"] = model.BookingCode;
            return RedirectToAction(nameof(Success), new { code = model.BookingCode });
        }

        public async Task<IActionResult> Success(string code)
        {
            var booking = await _db.TestDriveBookings
                .Include(t => t.Car)
                .FirstOrDefaultAsync(t => t.BookingCode == code);

            if (booking == null) return RedirectToAction(nameof(Index));

            ViewBag.EmailLog = await _db.EmailLogs
                .OrderByDescending(e => e.SentAt)
                .FirstOrDefaultAsync(e => e.ReferenceCode == code);

            return View(booking);
        }
    }
}

