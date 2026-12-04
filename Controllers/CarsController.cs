using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanXe.Data;
using WebsiteBanXe.Models;
using WebsiteBanXe.Services;

namespace WebsiteBanXe.Controllers
{
    public class CarsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly CarCostService _costService;

        public CarsController(ApplicationDbContext db, CarCostService costService)
        {
            _db = db;
            _costService = costService;
        }

        public async Task<IActionResult> Index(
            string? search,
            int? categoryId,
            string? brand,
            string? fuelType,
            string? transmission,
            int? seats,
            int? year,
            string? priceRange,
            string sortBy = "featured",
            int page = 1,
            int pageSize = 6)
        {
            var query = _db.Cars
                .Include(c => c.Category)
                .Where(c => c.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string kw = search.Trim();
                query = query.Where(c =>
                    c.Name.Contains(kw) ||
                    c.Brand.Contains(kw) ||
                    c.ShortDescription.Contains(kw) ||
                    c.Engine.Contains(kw));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(c => c.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(brand))
            {
                query = query.Where(c => c.Brand == brand);
            }

            if (!string.IsNullOrWhiteSpace(fuelType))
            {
                query = query.Where(c => c.FuelType == fuelType);
            }

            if (!string.IsNullOrWhiteSpace(transmission))
            {
                query = query.Where(c => c.Transmission.Contains(transmission));
            }

            if (seats.HasValue && seats.Value > 0)
            {
                query = query.Where(c => c.Seats == seats.Value);
            }

            if (year.HasValue && year.Value > 0)
            {
                query = query.Where(c => c.Year == year.Value);
            }

            if (!string.IsNullOrWhiteSpace(priceRange))
            {
                switch (priceRange)
                {
                    case "under-1000":
                        query = query.Where(c => (c.DiscountPrice ?? c.Price) < 1000000000m);
                        break;
                    case "1000-1600":
                        query = query.Where(c => (c.DiscountPrice ?? c.Price) >= 1000000000m && (c.DiscountPrice ?? c.Price) <= 1600000000m);
                        break;
                    case "1600-2500":
                        query = query.Where(c => (c.DiscountPrice ?? c.Price) > 1600000000m && (c.DiscountPrice ?? c.Price) <= 2500000000m);
                        break;
                    case "over-2500":
                        query = query.Where(c => (c.DiscountPrice ?? c.Price) > 2500000000m);
                        break;
                }
            }

            query = sortBy switch
            {
                "price-asc" => query.OrderBy(c => c.DiscountPrice ?? c.Price),
                "price-desc" => query.OrderByDescending(c => c.DiscountPrice ?? c.Price),
                "newest" => query.OrderByDescending(c => c.Year).ThenByDescending(c => c.Id),
                "popular" => query.OrderByDescending(c => c.ViewCount),
                _ => query.OrderByDescending(c => c.IsFeatured).ThenByDescending(c => c.Id)
            };

            int safePageSize = pageSize <= 0 ? 6 : pageSize;
            int totalCount = await query.CountAsync();
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalCount / safePageSize));
            int safePage = Math.Clamp(page, 1, totalPages);

            var cars = await query
                .Skip((safePage - 1) * safePageSize)
                .Take(safePageSize)
                .ToListAsync();

            var vm = new CarCatalogViewModel
            {
                Cars = cars,
                Categories = await _db.Categories.Where(c => c.IsActive).OrderBy(c => c.DisplayOrder).ToListAsync(),
                Brands = await _db.Cars.Where(c => c.IsActive).Select(c => c.Brand).Distinct().OrderBy(b => b).ToListAsync(),
                FuelTypes = await _db.Cars.Where(c => c.IsActive).Select(c => c.FuelType).Distinct().OrderBy(f => f).ToListAsync(),
                Years = await _db.Cars.Where(c => c.IsActive).Select(c => c.Year).Distinct().OrderByDescending(y => y).ToListAsync(),
                Search = search,
                CategoryId = categoryId,
                Brand = brand,
                FuelType = fuelType,
                Transmission = transmission,
                Seats = seats,
                Year = year,
                PriceRange = priceRange,
                SortBy = sortBy,
                TotalCount = totalCount,
                Page = safePage,
                PageSize = safePageSize
            };

            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var car = await _db.Cars
                .Include(c => c.Category)
                .Include(c => c.GalleryImages.OrderBy(g => g.DisplayOrder))
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (car == null) return NotFound();

            car.ViewCount++;
            await _db.SaveChangesAsync();

            var relatedCars = await _db.Cars
                .Include(c => c.Category)
                .Where(c => c.IsActive && c.Id != car.Id && (c.CategoryId == car.CategoryId || c.Brand == car.Brand))
                .OrderByDescending(c => c.IsFeatured)
                .Take(3)
                .ToListAsync();

            var vm = new CarDetailViewModel
            {
                Car = car,
                RelatedCars = relatedCars,
                DefaultCostBreakdown = _costService.CalculateRollingCost(car, "Phú Thọ / Tỉnh khác", true)
            };

            return View(vm);
        }

        // So sánh các mẫu xe
        public async Task<IActionResult> Compare(string? ids, int? car1, int? car2, int? car3)
        {
            var allCars = await _db.Cars
                .Include(c => c.Category)
                .Where(c => c.IsActive)
                .OrderBy(c => c.Brand)
                .ThenBy(c => c.Name)
                .ToListAsync();

            var selectedIds = new List<int>();
            if (!string.IsNullOrWhiteSpace(ids))
            {
                foreach (var part in ids.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(part.Trim(), out int parsed))
                        selectedIds.Add(parsed);
                }
            }

            if (car1.HasValue && car1.Value > 0) selectedIds.Add(car1.Value);
            if (car2.HasValue && car2.Value > 0) selectedIds.Add(car2.Value);
            if (car3.HasValue && car3.Value > 0) selectedIds.Add(car3.Value);

            selectedIds = selectedIds.Distinct().Take(3).ToList();

            if (!selectedIds.Any() && allCars.Count >= 2)
            {
                // Mặc định so sánh 3 mẫu xe tiêu biểu khi mới mở trang
                selectedIds.Add(allCars[0].Id);
                selectedIds.Add(allCars[1].Id);
                if (allCars.Count >= 3) selectedIds.Add(allCars[2].Id);
            }

            // Giữ nguyên thứ tự cột xe người dùng đã chọn
            var comparedCars = new List<Car>();
            foreach (var id in selectedIds)
            {
                var found = allCars.FirstOrDefault(c => c.Id == id);
                if (found != null) comparedCars.Add(found);
            }

            // Tính toán chi phí lăn bánh tạm tính cho từng xe đang so sánh
            var rollingCosts = new Dictionary<int, CostBreakdown>();
            foreach (var c in comparedCars)
            {
                rollingCosts[c.Id] = _costService.CalculateRollingCost(c, "Phú Thọ / Tỉnh khác", true);
            }

            ViewBag.AllCars = allCars;
            ViewBag.RollingCosts = rollingCosts;

            return View(comparedCars);
        }
    }
}

