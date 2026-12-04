using Microsoft.EntityFrameworkCore;
using WebsiteBanXe.Models;

namespace WebsiteBanXe.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(ApplicationDbContext context)
        {
            await context.Database.MigrateAsync();

            if (!await context.SiteSettings.AnyAsync())
            {
                var settings = new List<SiteSetting>
                {
                    new() { SettingKey = "SiteName", SettingValue = "AutoPro Luxury & EV Showroom", SettingGroup = "General", Description = "Tên thương hiệu Website" },
                    new() { SettingKey = "SiteSlogan", SettingValue = "Hệ Thống Phân Phối Ô Tô Chính Hãng & Đặt Cọc Trực Tuyến Hàng Đầu Việt Nam", SettingGroup = "General", Description = "Khẩu hiệu trang chủ" },
                    new() { SettingKey = "Hotline", SettingValue = "1900 6886 - 0988 224 802", SettingGroup = "Contact", Description = "Số điện thoại Hotline tư vấn 24/7" },
                    new() { SettingKey = "ContactEmail", SettingValue = "cskh@autopro-viettri.vn", SettingGroup = "Contact", Description = "Email chăm sóc khách hàng" },
                    new() { SettingKey = "ShowroomAddress", SettingValue = "Số 168 Đại lộ Hùng Vương, TP. Việt Trì, Tỉnh Phú Thọ", SettingGroup = "Contact", Description = "Địa chỉ trụ sở Showroom chính" },
                    new() { SettingKey = "WorkingHours", SettingValue = "08:00 - 20:00 (Tất cả các ngày trong tuần, kể cả Chủ Nhật & Lễ)", SettingGroup = "Contact", Description = "Giờ mở cửa" },
                    new() { SettingKey = "StripePublishableKey", SettingValue = "", SettingGroup = "Stripe", Description = "Stripe Publishable Key (Test/Live)" },
                    new() { SettingKey = "StripeSecretKey", SettingValue = "", SettingGroup = "Stripe", Description = "Stripe Secret Key" },
                    new() { SettingKey = "StripeWebhookSecret", SettingValue = "", SettingGroup = "Stripe", Description = "Stripe Webhook Endpoint Secret" },
                    new() { SettingKey = "DefaultDepositAmount", SettingValue = "20000000", SettingGroup = "Stripe", Description = "Mức đặt cọc trực tuyến mặc định (VNĐ)" },
                    new() { SettingKey = "SmtpHost", SettingValue = "smtp.gmail.com", SettingGroup = "Smtp", Description = "Máy chủ gửi mail SMTP" },
                    new() { SettingKey = "SmtpPort", SettingValue = "587", SettingGroup = "Smtp", Description = "Cổng SMTP (587 TLS / 465 SSL)" },
                    new() { SettingKey = "SmtpUser", SettingValue = "notify.autopro.showroom@gmail.com", SettingGroup = "Smtp", Description = "Tài khoản SMTP" },
                    new() { SettingKey = "SmtpPass", SettingValue = "your-app-password", SettingGroup = "Smtp", Description = "Mật khẩu ứng dụng SMTP" },
                    new() { SettingKey = "SmtpFromName", SettingValue = "AutoPro Showroom Việt Trì", SettingGroup = "Smtp", Description = "Tên hiển thị người gửi Email" }
                };
                context.SiteSettings.AddRange(settings);
                await context.SaveChangesAsync();
            }

            if (!await context.Users.AnyAsync())
            {
                var users = new List<AppUser>
                {
                    new()
                    {
                        FullName = "Nguyễn Đức Hùng (Quản trị viên)",
                        Email = "admin@autopro.vn",
                        Phone = "0988224802",
                        PasswordHash = "Admin@123",
                        Address = "Khoa CNTT - ĐH Công Nghiệp Việt Trì, Phú Thọ",
                        Role = "Admin",
                        IsActive = true
                    },
                    new()
                    {
                        FullName = "Trần Minh Tuấn (Tư vấn bán hàng)",
                        Email = "staff@autopro.vn",
                        Phone = "0912345678",
                        PasswordHash = "Staff@123",
                        Address = "Phường Gia Cẩm, TP. Việt Trì, Phú Thọ",
                        Role = "Staff",
                        IsActive = true
                    },
                    new()
                    {
                        FullName = "Lê Hoàng Nam",
                        Email = "khachhang@gmail.com",
                        Phone = "0977889900",
                        PasswordHash = "123456",
                        Address = "Số 45 Nguyễn Tất Thành, TP. Việt Trì, Phú Thọ",
                        Role = "Customer",
                        IsActive = true
                    }
                };
                context.Users.AddRange(users);
                await context.SaveChangesAsync();
            }

            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new() { Name = "SUV & Crossover", Slug = "suv-crossover", Description = "Dòng xe gầm cao đa dụng 5-7 chỗ, tầm nhìn thoáng, vận hành linh hoạt trên mọi địa hình.", IconClass = "bi-truck-front-fill", DisplayOrder = 1, IsActive = true },
                    new() { Name = "Sedan Sang Trọng", Slug = "sedan-sang-trong", Description = "Thiết kế lịch lãm, sang trọng, êm ái vượt trội dành cho doanh nhân và gia đình.", IconClass = "bi-car-front-fill", DisplayOrder = 2, IsActive = true },
                    new() { Name = "Xe Ô Tô Điện (EV)", Slug = "xe-o-to-dien-ev", Description = "Công nghệ xanh tương lai, miễn 100% lệ phí trước bạ, trợ lý ảo thông minh & ADAS.", IconClass = "bi-lightning-charge-fill", DisplayOrder = 3, IsActive = true },
                    new() { Name = "MPV Gia Đình 7 Chỗ", Slug = "mpv-gia-dinh", Description = "Không gian nội thất thương gia rộng rãi bậc nhất cho gia đình lớn và đưa đón VIP.", IconClass = "bi-people-fill", DisplayOrder = 4, IsActive = true },
                    new() { Name = "Bán Tải (Pickup)", Slug = "ban-tai-pickup", Description = "Mạnh mẽ, bền bỉ, khả năng lội nước và chinh phục off-road đỉnh cao.", IconClass = "bi-compass-fill", DisplayOrder = 5, IsActive = true },
                    new() { Name = "Thể Thao & Coupe", Slug = "the-thao-coupe", Description = "Thiết kế khí động học cuốn hút, tăng tốc bứt phá mang lại cảm xúc cầm lái thuần khiết.", IconClass = "bi-speedometer2", DisplayOrder = 6, IsActive = true }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            if (!await context.Cars.AnyAsync())
            {
                var cats = await context.Categories.ToDictionaryAsync(c => c.Slug, c => c.Id);

                var cars = new List<Car>
                {
                    new()
                    {
                        Name = "VinFast VF 8 Plus AWD 2026",
                        Slug = "vinfast-vf8-plus-awd-2026",
                        Brand = "VinFast",
                        ModelCode = "VF8-PLUS-2026",
                        Year = 2026,
                        Condition = "Xe mới 100%",
                        CategoryId = cats["xe-o-to-dien-ev"],
                        Price = 1299000000,
                        DiscountPrice = 1199000000,
                        DepositAmount = 20000000,
                        ThumbnailUrl = "https://images.unsplash.com/photo-1617788138017-80ad40651399?auto=format&fit=crop&w=1000&q=80",
                        BannerUrl = "https://images.unsplash.com/photo-1617788138017-80ad40651399?auto=format&fit=crop&w=1600&q=85",
                        FuelType = "Điện (EV)",
                        Transmission = "Hộp số đơn cấp EV",
                        DriveType = "AWD (2 cầu toàn thời gian)",
                        Engine = "Dual Motor Điện 300 kW + Pin CATL 87.7 kWh",
                        HorsePower = "402 mã lực",
                        Torque = "620 Nm tức thời",
                        FuelConsumption = "471 km / 1 lần sạc đầy (WLTP)",
                        Dimensions = "4.750 x 1.934 x 1.667 mm",
                        Wheelbase = "2.950 mm",
                        GroundClearance = "179 mm",
                        Seats = 5,
                        ExteriorColors = "Trắng Brahminy, Đen Huyền Bí, Đỏ Crimson, Xanh VinFast, Xám Neptune",
                        InteriorColors = "Da Vegan Nâu Saddle, Đen Granite, Kem Cotton",
                        SafetyFeatures = "11 túi khí an toàn, Gói hỗ trợ lái nâng cao ADAS cấp độ 2+, Phanh tự động khẩn cấp AEB, Giữ làn đường, Camera 360 độ 3D, Cảnh báo điểm mù.",
                        ComfortFeatures = "Màn hình trung tâm 15.6 inch độ phân giải cao, Hiển thị HUD trên kính lái, Cửa sổ trời toàn cảnh Panorama, Ghế sưởi & thông gió 2 hàng ghế, Trợ lý ảo Vivi tiếng Việt.",
                        ShortDescription = "Mẫu SUV điện hạng D thông minh của VinFast với 402 mã lực, dẫn động 2 cầu AWD và ưu đãi miễn 100% lệ phí trước bạ.",
                        Description = "VinFast VF 8 Plus AWD 2026 là sự kết hợp hoàn hảo giữa thiết kế Ý từ studio Pininfarina và công nghệ xe điện thông minh tiên tiến. Xe sở hữu động cơ điện kép cho công suất 402 mã lực, tăng tốc 0-100km/h chỉ trong 5.5 giây cùng hệ thống pin CATL dung lượng cao cho quãng đường di chuyển lên tới 471km mỗi lần sạc.",
                        StockQuantity = 8,
                        IsFeatured = true,
                        IsBestSeller = true,
                        IsNewArrival = true,
                        ViewCount = 1540
                    },
                    new()
                    {
                        Name = "Mercedes-Benz GLC 300 4MATIC All-New 2026",
                        Slug = "mercedes-benz-glc-300-4matic-2026",
                        Brand = "Mercedes-Benz",
                        ModelCode = "X254-GLC300",
                        Year = 2026,
                        Condition = "Xe mới 100%",
                        CategoryId = cats["suv-crossover"],
                        Price = 2839000000,
                        DiscountPrice = 2769000000,
                        DepositAmount = 50000000,
                        ThumbnailUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=1000&q=80",
                        BannerUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=1600&q=85",
                        FuelType = "Hybrid",
                        Transmission = "Tự động 9 cấp 9G-TRONIC",
                        DriveType = "4MATIC (AWD)",
                        Engine = "2.0L I4 Turbo + Mild-Hybrid 48V ISG",
                        HorsePower = "258 mã lực (+23 hp EQ Boost)",
                        Torque = "400 Nm @ 2.000 - 3.200 v/p",
                        FuelConsumption = "7.8 L / 100 km",
                        Dimensions = "4.716 x 1.934 x 1.640 mm",
                        Wheelbase = "2.888 mm",
                        GroundClearance = "185 mm",
                        Seats = 5,
                        ExteriorColors = "Trắng Polar, Đen Obsidian, Đỏ Hyacinth, Xanh Cavansite",
                        InteriorColors = "Da Nappa Đen, Da Nappa Nâu Sienna",
                        SafetyFeatures = "Đèn Digital Light thông minh, Gói an toàn Driving Assistance Plus, Camera 360 với tính năng Nắp ca-pô trong suốt (Transparent Bonnet), 9 túi khí, Hỗ trợ đỗ xe tự động.",
                        ComfortFeatures = "Hệ thống giải trí MBUX thế hệ mới màn hình dọc 11.9 inch, Âm thanh vòm Burmester 3D 15 loa 710W, Đèn viền nội thất 64 màu, Gói ngoại thất AMG Line thể thao.",
                        ShortDescription = "Ông vua phân khúc SUV hạng sang cỡ trung tại Việt Nam với công nghệ Mild-Hybrid 48V, đèn Digital Light và loa Burmester 3D.",
                        Description = "Mercedes-Benz GLC 300 4MATIC thế hệ X254 hoàn toàn mới khẳng định vị thế dẫn đầu phân khúc SUV hạng sang tại Việt Nam. Không gian nội thất lột xác lấy cảm hứng từ S-Class cùng động cơ Mild-Hybrid êm ái, mạnh mẽ.",
                        StockQuantity = 4,
                        IsFeatured = true,
                        IsBestSeller = true,
                        IsNewArrival = false,
                        ViewCount = 2180
                    },
                    new()
                    {
                        Name = "Mazda CX-5 2.0L Premium Sport 2026",
                        Slug = "mazda-cx5-20-premium-sport-2026",
                        Brand = "Mazda",
                        ModelCode = "CX5-PRE-SPORT",
                        Year = 2026,
                        Condition = "Xe mới 100%",
                        CategoryId = cats["suv-crossover"],
                        Price = 869000000,
                        DiscountPrice = 829000000,
                        DepositAmount = 20000000,
                        ThumbnailUrl = "https://images.unsplash.com/photo-1549399542-7e3f8b79c341?auto=format&fit=crop&w=1000&q=80",
                        BannerUrl = "https://images.unsplash.com/photo-1549399542-7e3f8b79c341?auto=format&fit=crop&w=1600&q=85",
                        FuelType = "Xăng",
                        Transmission = "Tự động 6 cấp (6AT SkyActiv)",
                        DriveType = "FWD (Cầu trước)",
                        Engine = "SkyActiv-G 2.0L phun xăng trực tiếp",
                        HorsePower = "154 mã lực @ 6.000 v/p",
                        Torque = "200 Nm @ 4.000 v/p",
                        FuelConsumption = "6.9 L / 100 km",
                        Dimensions = "4.590 x 1.845 x 1.680 mm",
                        Wheelbase = "2.700 mm",
                        GroundClearance = "200 mm",
                        Seats = 5,
                        ExteriorColors = "Đỏ Soul Red Crystal, Trắng Snowflake, Xám Machine Grey, Đen Jet Black, Xanh Deep Crystal",
                        InteriorColors = "Da Nappa Đen chỉ đỏ Sport",
                        SafetyFeatures = "Gói an toàn chủ động i-Activsense: Cảnh báo điểm mù BSM, Cảnh báo phương tiện cắt ngang RCTA, Hỗ trợ giữ làn LAS, Kiểm soát hành trình thích ứng MRCC, Camera 360.",
                        ComfortFeatures = "Hệ thống 10 loa Bose cao cấp, Màn hình HUD kính lái, Làm mát ghế trước, Cốp điện rảnh tay, Cửa sổ trời, Kết nối Apple CarPlay không dây.",
                        ShortDescription = "Mẫu C-SUV bán chạy số 1 thị trường Việt Nam với ngôn ngữ thiết kế KODO, 10 loa Bose và gói an toàn i-Activsense.",
                        Description = "Mazda CX-5 2026 tiếp tục thống trị phân khúc C-SUV nhờ thiết kế KODO sang trọng, trang bị tiện nghi vượt tầm giá và chi phí vận hành tiết kiệm.",
                        StockQuantity = 12,
                        IsFeatured = true,
                        IsBestSeller = true,
                        IsNewArrival = false,
                        ViewCount = 3120
                    },
                    new()
                    {
                        Name = "Toyota Camry 2.5HEV TOP Hybrid 2026",
                        Slug = "toyota-camry-25hev-top-hybrid-2026",
                        Brand = "Toyota",
                        ModelCode = "CAMRY-HEV-TOP",
                        Year = 2026,
                        Condition = "Xe mới 100%",
                        CategoryId = cats["sedan-sang-trong"],
                        Price = 1530000000,
                        DiscountPrice = 1485000000,
                        DepositAmount = 30000000,
                        ThumbnailUrl = "https://images.unsplash.com/photo-1621007947382-bb3c3994e3fb?auto=format&fit=crop&w=1000&q=80",
                        BannerUrl = "https://images.unsplash.com/photo-1621007947382-bb3c3994e3fb?auto=format&fit=crop&w=1600&q=85",
                        FuelType = "Hybrid",
                        Transmission = "Tự động vô cấp e-CVT",
                        DriveType = "FWD (Cầu trước)",
                        Engine = "2.5L Dynamic Force + Mô-tơ điện Toyota Hybrid thế hệ 5",
                        HorsePower = "231 mã lực tổng hợp",
                        Torque = "221 Nm + 202 Nm mô-tơ điện",
                        FuelConsumption = "4.2 L / 100 km hỗn hợp",
                        Dimensions = "4.920 x 1.840 x 1.445 mm",
                        Wheelbase = "2.825 mm",
                        GroundClearance = "140 mm",
                        Seats = 5,
                        ExteriorColors = "Đen Ánh Kim, Trắng Ngọc Trai, Đỏ Emotional, Xám Celestite",
                        InteriorColors = "Da Bò Đen, Da Kem Macadamia",
                        SafetyFeatures = "Toyota Safety Sense 3.0 (TSS 3.0), 7 túi khí, Phanh hỗ trợ đỗ xe PKSB, Cảnh báo điểm mù BSM, Camera 360 độ toàn cảnh.",
                        ComfortFeatures = "Hàng ghế sau thương gia chỉnh điện thông qua bảng điều khiển cảm ứng ở bệ tỳ tay, Điều hòa tự động 3 vùng độc lập Nanoe-X, Cửa sổ trời toàn cảnh Panorama, 9 loa JBL.",
                        ShortDescription = "Chuẩn mực Sedan doanh nhân thế hệ thứ 9 hoàn toàn mới với động cơ Hybrid thế hệ 5 siêu tiết kiệm 4.2L/100km.",
                        Description = "Toyota Camry 2.5HEV TOP 2026 lột xác với diện mạo Hammerhead trẻ trung, khung gầm TNGA đầm chắc và hệ truyền động Hybrid thế hệ thứ 5 êm ái tĩnh lặng tuyệt đối.",
                        StockQuantity = 6,
                        IsFeatured = true,
                        IsBestSeller = true,
                        IsNewArrival = true,
                        ViewCount = 1890
                    },
                    new()
                    {
                        Name = "Hyundai Santa Fe Calligraphy 2.5 Turbo 2026",
                        Slug = "hyundai-santa-fe-calligraphy-25-turbo-2026",
                        Brand = "Hyundai",
                        ModelCode = "MX5-CALLIGRAPHY",
                        Year = 2026,
                        Condition = "Xe mới 100%",
                        CategoryId = cats["suv-crossover"],
                        Price = 1365000000,
                        DiscountPrice = 1335000000,
                        DepositAmount = 25000000,
                        ThumbnailUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&w=1000&q=80",
                        BannerUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&w=1600&q=85",
                        FuelType = "Xăng",
                        Transmission = "Ly hợp kép 8 cấp ướt (8DCT)",
                        DriveType = "HTRAC (AWD 4 bánh toàn thời gian)",
                        Engine = "Smartstream G2.5 T-GDI Tăng áp",
                        HorsePower = "281 mã lực @ 5.800 v/p",
                        Torque = "422 Nm @ 1.700 - 4.000 v/p",
                        FuelConsumption = "8.4 L / 100 km",
                        Dimensions = "4.830 x 1.900 x 1.780 mm",
                        Wheelbase = "2.815 mm",
                        GroundClearance = "177 mm",
                        Seats = 7,
                        ExteriorColors = "Trắng Ngọc Trai, Đen Phantom, Vàng Đồng Earthy Brass, Xanh Lục Bảo",
                        InteriorColors = "Da Nappa Nâu Pecan, Da Nappa Đen",
                        SafetyFeatures = "Gói an toàn Hyundai SmartSense thế hệ mới, Hỗ trợ phòng tránh va chạm trước FCA-2, Giữ làn LFA-2, Gương chiếu hậu kỹ thuật số Digital Center Mirror.",
                        ComfortFeatures = "Cặp màn hình cong 12.3 inch kép, Hàng ghế thứ 2 độc lập Captain Seat chỉnh điện, Sạc không dây kép 2 điện thoại, Ngăn khử trùng tia UV-C, 12 loa Bose.",
                        ShortDescription = "SUV 7 chỗ thế hệ mới thiết kế vuông vức bề thế, động cơ 2.5L Turbo 281 mã lực mạnh nhất phân khúc.",
                        Description = "Hyundai Santa Fe Calligraphy 2.5 Turbo 2026 gây ấn tượng mạnh với ngoại hình boxy nam tính, cụm đèn H-Light đặc trưng và khoang nội thất hạng thương gia với ghế Captain Seat.",
                        StockQuantity = 7,
                        IsFeatured = true,
                        IsBestSeller = false,
                        IsNewArrival = true,
                        ViewCount = 1650
                    },
                    new()
                    {
                        Name = "Ford Ranger Wildtrak 2.0L Bi-Turbo 4x4 2026",
                        Slug = "ford-ranger-wildtrak-20-biturbo-4x4-2026",
                        Brand = "Ford",
                        ModelCode = "RANGER-WILDTRAK",
                        Year = 2026,
                        Condition = "Xe mới 100%",
                        CategoryId = cats["ban-tai-pickup"],
                        Price = 979000000,
                        DiscountPrice = 945000000,
                        DepositAmount = 20000000,
                        ThumbnailUrl = "https://images.unsplash.com/photo-1559416523-140ddc3d238c?auto=format&fit=crop&w=1000&q=80",
                        BannerUrl = "https://images.unsplash.com/photo-1559416523-140ddc3d238c?auto=format&fit=crop&w=1600&q=85",
                        FuelType = "Dầu Diesel",
                        Transmission = "Tự động 10 cấp SelectShift",
                        DriveType = "4WD (2 cầu chủ động gài cầu điện tử)",
                        Engine = "Diesel 2.0L Bi-Turbo Tăng áp kép",
                        HorsePower = "210 mã lực @ 3.750 v/p",
                        Torque = "500 Nm @ 1.750 - 2.000 v/p",
                        FuelConsumption = "7.5 L / 100 km",
                        Dimensions = "5.362 x 1.918 x 1.875 mm",
                        Wheelbase = "3.270 mm",
                        GroundClearance = "235 mm",
                        Seats = 5,
                        ExteriorColors = "Vàng Luxe, Cam Sedona, Đen Tuyền, Trắng Kim Cương, Xám Meteor",
                        InteriorColors = "Da Đen thêu chỉ Cam Wildtrak",
                        SafetyFeatures = "7 túi khí, Kiểm soát tốc độ tự động thông minh ACC với Stop & Go, Đèn pha LED Matrix chống chói, Camera 360 độ với chế độ xem Off-road, Khoá vi sai cầu sau điện tử.",
                        ComfortFeatures = "Màn hình giải trí cảm ứng dọc 12 inch SYNC 4A, Cần số điện tử E-Shifter, Phanh tay điện tử, Bậc bước chân bên hông thùng hàng.",
                        ShortDescription = "Vua bán tải tại Việt Nam với động cơ 2.0L Bi-Turbo 500Nm, hộp số tự động 10 cấp và 6 chế độ lái địa hình.",
                        Description = "Ford Ranger Wildtrak 2.0L Bi-Turbo 4x4 là biểu tượng của phân khúc xe bán tải với khả năng lội nước sâu 800mm, tải trọng ấn tượng cùng khoang cabin tiện nghi như một mẫu SUV cao cấp.",
                        StockQuantity = 9,
                        IsFeatured = true,
                        IsBestSeller = true,
                        IsNewArrival = false,
                        ViewCount = 2410
                    },
                    new()
                    {
                        Name = "BMW 320i M Sport LCI 2026",
                        Slug = "bmw-320i-m-sport-lci-2026",
                        Brand = "BMW",
                        ModelCode = "G20-LCI-320MS",
                        Year = 2026,
                        Condition = "Xe mới 100%",
                        CategoryId = cats["sedan-sang-trong"],
                        Price = 1719000000,
                        DiscountPrice = 1659000000,
                        DepositAmount = 30000000,
                        ThumbnailUrl = "https://images.unsplash.com/photo-1555215695-3004980ad54e?auto=format&fit=crop&w=1000&q=80",
                        BannerUrl = "https://images.unsplash.com/photo-1555215695-3004980ad54e?auto=format&fit=crop&w=1600&q=85",
                        FuelType = "Xăng",
                        Transmission = "Tự động 8 cấp Steptronic Sport",
                        DriveType = "RWD (Cầu sau chuẩn thể thao)",
                        Engine = "2.0L BMW TwinPower Turbo (B48)",
                        HorsePower = "184 mã lực @ 5.000 - 6.500 v/p",
                        Torque = "300 Nm @ 1.350 - 4.000 v/p",
                        FuelConsumption = "6.7 L / 100 km",
                        Dimensions = "4.713 x 1.827 x 1.440 mm",
                        Wheelbase = "2.851 mm",
                        GroundClearance = "136 mm",
                        Seats = 5,
                        ExteriorColors = "Xanh Portimao Blue, Trắng Mineral White, Đen Sapphire, Xám Skyscraper",
                        InteriorColors = "Da Sensatec Đen chỉ xanh M, Đỏ Tacora",
                        SafetyFeatures = "Hệ thống hỗ trợ lùi xe tự động nhớ 50m Reversing Assistant, Hệ thống kiểm soát ổn định thân xe DSC, 6 túi khí, Khung gầm M Sport cứng vững.",
                        ComfortFeatures = "Màn hình cong BMW Curved Display (12.3 inch + 14.9 inch) chạy iDrive 8.5, Vô lăng M Sport, Âm thanh Harman Kardon 16 loa 464W, Cần số lẫy pha lê.",
                        ShortDescription = "Sedan hạng sang mang cảm giác lái thể thao thuần khiết nhất phân khúc với dẫn động cầu sau RWD và màn hình cong BMW Curved Display.",
                        Description = "BMW 320i M Sport LCI 2026 chinh phục mọi tín đồ đam mê cầm lái với tỷ lệ phân bổ trọng lượng 50:50 hoàn hảo, hệ thống treo M Sport sắc bén và khoang lái kỹ thuật số hiện đại.",
                        StockQuantity = 5,
                        IsFeatured = false,
                        IsBestSeller = false,
                        IsNewArrival = true,
                        ViewCount = 1420
                    },
                    new()
                    {
                        Name = "VinFast VF 9 Plus 6-Seater Captain 2026",
                        Slug = "vinfast-vf9-plus-captain-2026",
                        Brand = "VinFast",
                        ModelCode = "VF9-PLUS-CAP",
                        Year = 2026,
                        Condition = "Xe mới 100%",
                        CategoryId = cats["xe-o-to-dien-ev"],
                        Price = 1799000000,
                        DiscountPrice = 1685000000,
                        DepositAmount = 30000000,
                        ThumbnailUrl = "https://images.unsplash.com/photo-1563720223185-11003d516935?auto=format&fit=crop&w=1000&q=80",
                        BannerUrl = "https://images.unsplash.com/photo-1563720223185-11003d516935?auto=format&fit=crop&w=1600&q=85",
                        FuelType = "Điện (EV)",
                        Transmission = "Hộp số đơn cấp EV",
                        DriveType = "AWD (2 cầu toàn thời gian)",
                        Engine = "Dual Motor 300 kW + Pin CATL 123 kWh",
                        HorsePower = "402 mã lực",
                        Torque = "620 Nm",
                        FuelConsumption = "626 km / 1 lần sạc đầy (WLTP)",
                        Dimensions = "5.118 x 2.254 x 1.696 mm",
                        Wheelbase = "3.150 mm",
                        GroundClearance = "184 mm (Hệ thống treo khí nén nâng hạ gầm)",
                        Seats = 6,
                        ExteriorColors = "Đen Huyền Bí, Trắng Ngọc Trai, Xanh VinFast, Đỏ Chủ Tịch",
                        InteriorColors = "Da Nappa Nâu Saddle, Da Kem",
                        SafetyFeatures = "11 túi khí, Hệ thống treo khí nén điện tử, Gói ADAS toàn diện, Cửa hít tự động, Kính cách âm 2 lớp toàn bộ xe.",
                        ComfortFeatures = "Hàng ghế thứ 2 thương gia Captain Seat tích hợp massage, sưởi và làm mát, Màn hình giải trí 8 inch cho hàng ghế sau, Trần kính toàn cảnh.",
                        ShortDescription = "SUV điện Full-Size hạng E đẳng cấp Chủ tịch với tầm hoạt động 626km, hệ thống treo khí nén và ghế thương gia massage.",
                        Description = "VinFast VF 9 Plus 6 chỗ Captain là mẫu SUV điện cỡ lớn đầu bảng của VinFast, mang đến trải nghiệm di chuyển êm ái như chuyên cơ mặt đất nhờ hệ thống treo khí nén điện tử và dung lượng pin 123 kWh.",
                        StockQuantity = 4,
                        IsFeatured = true,
                        IsBestSeller = false,
                        IsNewArrival = true,
                        ViewCount = 1350
                    },
                    new()
                    {
                        Name = "Kia Carnival 2.2D Signature 7 Chỗ Royal 2026",
                        Slug = "kia-carnival-22d-signature-7s-2026",
                        Brand = "Kia",
                        ModelCode = "CARNIVAL-SIG-7S",
                        Year = 2026,
                        Condition = "Xe mới 100%",
                        CategoryId = cats["mpv-gia-dinh"],
                        Price = 1479000000,
                        DiscountPrice = 1429000000,
                        DepositAmount = 25000000,
                        ThumbnailUrl = "https://images.unsplash.com/photo-1503376780353-7e6692767b70?auto=format&fit=crop&w=1000&q=80",
                        BannerUrl = "https://images.unsplash.com/photo-1503376780353-7e6692767b70?auto=format&fit=crop&w=1600&q=85",
                        FuelType = "Dầu Diesel",
                        Transmission = "Tự động 8 cấp (8AT)",
                        DriveType = "FWD (Cầu trước)",
                        Engine = "Smartstream 2.2L Diesel CRDi",
                        HorsePower = "199 mã lực @ 3.800 v/p",
                        Torque = "440 Nm @ 1.750 - 2.750 v/p",
                        FuelConsumption = "6.8 L / 100 km",
                        Dimensions = "5.155 x 1.995 x 1.775 mm",
                        Wheelbase = "3.090 mm",
                        GroundClearance = "172 mm",
                        Seats = 7,
                        ExteriorColors = "Trắng Glacial, Đen Aurora, Xanh Astra, Xám Ceramic",
                        InteriorColors = "Da Nấu Taupe sang trọng",
                        SafetyFeatures = "Gói an toàn ADAS 2.0, Cảnh báo điểm mù hiển thị hình ảnh trên màn hình BVM, Hỗ trợ tránh va chạm phía trước FCA, 8 túi khí.",
                        ComfortFeatures = "Cửa trượt điện thông minh 2 bên, Hàng ghế 2 chỉnh điện có đệm đỡ bắp chân, chế độ thư giãn không trọng lực 1 chạm, 12 loa Bose, Cửa sổ trời đôi.",
                        ShortDescription = "MPV cỡ lớn chuẩn chuyên cơ mặt đất dành cho gia đình và doanh nghiệp VIP với ghế thương gia không trọng lực.",
                        Description = "Kia Carnival 2.2D Signature 2026 là sự lựa chọn không đối thủ trong phân khúc MPV cỡ lớn tại Việt Nam, kết hợp vẻ ngoài lịch lãm của SUV cùng không gian nội thất rộng rãi bậc nhất.",
                        StockQuantity = 6,
                        IsFeatured = false,
                        IsBestSeller = true,
                        IsNewArrival = false,
                        ViewCount = 1720
                    },
                    new()
                    {
                        Name = "Ford Everest Platinum 2.0L Bi-Turbo 4WD 2026",
                        Slug = "ford-everest-platinum-4wd-2026",
                        Brand = "Ford",
                        ModelCode = "EVEREST-PLATINUM",
                        Year = 2026,
                        Condition = "Xe mới 100%",
                        CategoryId = cats["suv-crossover"],
                        Price = 1545000000,
                        DiscountPrice = 1515000000,
                        DepositAmount = 30000000,
                        ThumbnailUrl = "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?auto=format&fit=crop&w=1000&q=80",
                        BannerUrl = "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?auto=format&fit=crop&w=1600&q=85",
                        FuelType = "Dầu Diesel",
                        Transmission = "Tự động 10 cấp SelectShift",
                        DriveType = "4WD (2 cầu chủ động thông minh)",
                        Engine = "2.0L Bi-Turbo Diesel",
                        HorsePower = "210 mã lực",
                        Torque = "500 Nm",
                        FuelConsumption = "7.8 L / 100 km",
                        Dimensions = "4.914 x 1.923 x 1.842 mm",
                        Wheelbase = "2.900 mm",
                        GroundClearance = "200 mm",
                        Seats = 7,
                        ExteriorColors = "Nâu Equinox, Trắng Tuyết, Đen Tuyền, Xám Meteor",
                        InteriorColors = "Da Nappa Đen họa tiết kim cương Platinum",
                        SafetyFeatures = "Đèn Matrix LED, Hỗ trợ đỗ xe tự động toàn phần, 7 túi khí, Kiểm soát đổ đèo, Khóa vi sai cầu sau điện tử.",
                        ComfortFeatures = "Hệ thống âm thanh 12 loa B&O (Bang & Olufsen) Đan Mạch, Hàng ghế thứ 3 gập điện, Thông gió & sưởi ghế trước, Màn hình trung tâm 12 inch.",
                        ShortDescription = "Phiên bản cao cấp nhất của dòng SUV 7 chỗ Ford Everest với 12 loa B&O, ghế da quả trám và mâm 20 inch Platinum.",
                        Description = "Ford Everest Platinum 4WD 2026 nâng tầm trải nghiệm SUV 7 chỗ với dàn âm thanh B&O trứ danh, khả năng cách âm vượt trội và sức mạnh vượt địa hình đáng nể.",
                        StockQuantity = 5,
                        IsFeatured = false,
                        IsBestSeller = true,
                        IsNewArrival = true,
                        ViewCount = 1590
                    },
                    new()
                    {
                        Name = "Mercedes-Benz C 300 AMG Line 2026",
                        Slug = "mercedes-benz-c300-amg-line-2026",
                        Brand = "Mercedes-Benz",
                        ModelCode = "W206-C300-AMG",
                        Year = 2026,
                        Condition = "Xe mới 100%",
                        CategoryId = cats["sedan-sang-trong"],
                        Price = 2099000000,
                        DiscountPrice = 1999000000,
                        DepositAmount = 40000000,
                        ThumbnailUrl = "https://images.unsplash.com/photo-1617531653332-bd46c24f2068?auto=format&fit=crop&w=1000&q=80",
                        BannerUrl = "https://images.unsplash.com/photo-1617531653332-bd46c24f2068?auto=format&fit=crop&w=1600&q=85",
                        FuelType = "Hybrid",
                        Transmission = "Tự động 9 cấp 9G-TRONIC",
                        DriveType = "RWD (Cầu sau)",
                        Engine = "2.0L Turbo + EQ Boost 48V",
                        HorsePower = "258 mã lực",
                        Torque = "400 Nm",
                        FuelConsumption = "7.1 L / 100 km",
                        Dimensions = "4.751 x 1.820 x 1.437 mm",
                        Wheelbase = "2.865 mm",
                        GroundClearance = "135 mm",
                        Seats = 5,
                        ExteriorColors = "Trắng Polar, Đen Obsidian, Đỏ Hyacinth, Xanh Sodalite",
                        InteriorColors = "Da Artico Đen AMG, Nâu Sienna",
                        SafetyFeatures = "Hệ thống đèn pha Digital Light với công nghệ chiếu sáng 2.6 triệu điểm ảnh, Hỗ trợ giữ khoảng cách DISTRONIC, Camera 360.",
                        ComfortFeatures = "Âm thanh Burmester 3D 15 loa, Cửa sổ trời siêu rộng Panoramic, Màn hình giải trí trung tâm 11.9 inch nghiêng 6 độ về phía người lái.",
                        ShortDescription = "Tiểu S-Class với gói trang bị thể thao AMG Line, tăng tốc 0-100km/h chỉ trong 6.0 giây và đèn pha Digital Light.",
                        Description = "Mercedes-Benz C 300 AMG 2026 mang ngôn ngữ Sensual Purity quyến rũ cùng hiệu năng vận hành mạnh mẽ 258 mã lực, xứng danh mẫu sedan hạng sang cỡ C được khao khát nhất.",
                        StockQuantity = 3,
                        IsFeatured = false,
                        IsBestSeller = false,
                        IsNewArrival = false,
                        ViewCount = 1280
                    },
                    new()
                    {
                        Name = "Porsche Taycan 4S Cross Turismo 2026",
                        Slug = "porsche-taycan-4s-cross-turismo-2026",
                        Brand = "Porsche",
                        ModelCode = "TAYCAN-4S-CT",
                        Year = 2026,
                        Condition = "Xe mới 100%",
                        CategoryId = cats["the-thao-coupe"],
                        Price = 5520000000,
                        DiscountPrice = 5320000000,
                        DepositAmount = 100000000,
                        ThumbnailUrl = "https://images.unsplash.com/photo-1614162692292-7ac56d7f7f1e?auto=format&fit=crop&w=1000&q=80",
                        BannerUrl = "https://images.unsplash.com/photo-1614162692292-7ac56d7f7f1e?auto=format&fit=crop&w=1600&q=85",
                        FuelType = "Điện (EV)",
                        Transmission = "Hộp số 2 cấp Porsche trên cầu sau",
                        DriveType = "AWD (Porsche Traction Management)",
                        Engine = "Dual Permanent Magnet Synchronous Motors + Performance Battery Plus 93.4 kWh",
                        HorsePower = "571 mã lực (Launch Control Overboost)",
                        Torque = "650 Nm",
                        FuelConsumption = "490 km / 1 lần sạc (Kiến trúc 800V sạc siêu nhanh)",
                        Dimensions = "4.974 x 1.967 x 1.409 mm",
                        Wheelbase = "2.904 mm",
                        GroundClearance = "146 mm (Treo khí nén PASM)",
                        Seats = 4,
                        ExteriorColors = "Xanh Frozen Blue, Trắng Carrara, Xám Crayon, Đỏ Carmine",
                        InteriorColors = "Da Club Leather Olea Truffle Brown, Đen/Đỏ Bordeaux",
                        SafetyFeatures = "Hệ thống phanh gốm hiệu suất cao PSCB, Đánh lái trục sau, Kiểm soát khung gầm chủ động Porsche 4D Chassis Control, Night Vision Assist.",
                        ComfortFeatures = "Gói kích hoạt thể thao Sport Chrono, 4 màn hình kỹ thuật số bao gồm màn hình ghế phụ, Âm thanh vòm Bose Surround 14 loa 710W.",
                        ShortDescription = "Tuyệt phẩm xe thể thao thuần điện từ Stuttgart Đức, tăng tốc 0-100km/h chỉ 4.1 giây với kiến trúc điện 800V.",
                        Description = "Porsche Taycan 4S Cross Turismo 2026 định nghĩa lại chuẩn mực xe thể thao hiệu năng cao kỷ nguyên điện hóa với linh hồn Porsche thuần khiết và khả năng bứt tốc ngoạn mục.",
                        StockQuantity = 2,
                        IsFeatured = true,
                        IsBestSeller = false,
                        IsNewArrival = true,
                        ViewCount = 1950
                    }
                };

                context.Cars.AddRange(cars);
                await context.SaveChangesAsync();

                // Seed Gallery Images cho từng xe (Ngoại thất, Nội thất, Khoang lái, Chi tiết)
                var galleryList = new List<CarImage>();
                string[] extraImages =
                {
                    "https://images.unsplash.com/photo-1542282088-72c9c27ed0cd?auto=format&fit=crop&w=1000&q=80",
                    "https://images.unsplash.com/photo-1502877338535-766e1452684a?auto=format&fit=crop&w=1000&q=80",
                    "https://images.unsplash.com/photo-1494976388531-d1058494cdd8?auto=format&fit=crop&w=1000&q=80",
                    "https://images.unsplash.com/photo-1583121274602-3e2820c69888?auto=format&fit=crop&w=1000&q=80"
                };

                foreach (var car in cars)
                {
                    galleryList.Add(new CarImage
                    {
                        CarId = car.Id,
                        ImageUrl = car.ThumbnailUrl,
                        Caption = $"Ngoại thất góc chính diện {car.Name}",
                        ImageType = "Ngoại thất",
                        DisplayOrder = 1
                    });
                    galleryList.Add(new CarImage
                    {
                        CarId = car.Id,
                        ImageUrl = extraImages[0],
                        Caption = $"Khoang lái & Màn hình trung tâm {car.Name}",
                        ImageType = "Khoang lái",
                        DisplayOrder = 2
                    });
                    galleryList.Add(new CarImage
                    {
                        CarId = car.Id,
                        ImageUrl = extraImages[1],
                        Caption = $"Góc nghiêng thể thao & Mâm hợp kim {car.Name}",
                        ImageType = "Ngoại thất",
                        DisplayOrder = 3
                    });
                    galleryList.Add(new CarImage
                    {
                        CarId = car.Id,
                        ImageUrl = extraImages[2],
                        Caption = $"Chi tiết cụm đèn LED & Thiết kế khí động học {car.Name}",
                        ImageType = "Chi tiết",
                        DisplayOrder = 4
                    });
                }

                context.CarImages.AddRange(galleryList);
                await context.SaveChangesAsync();
            }

            if (!await context.CarOrders.AnyAsync())
            {
                var firstCar = await context.Cars.FirstAsync(c => c.Slug == "vinfast-vf8-plus-awd-2026");
                var secondCar = await context.Cars.FirstAsync(c => c.Slug == "mazda-cx5-20-premium-sport-2026");
                var customer = await context.Users.FirstOrDefaultAsync(u => u.Role == "Customer");

                var orders = new List<CarOrder>
                {
                    new()
                    {
                        OrderCode = "ORD-20261101-8801",
                        CarId = firstCar.Id,
                        UserId = customer?.Id,
                        CustomerName = "Lê Hoàng Nam",
                        CustomerPhone = "0977889900",
                        CustomerEmail = "khachhang@gmail.com",
                        CustomerAddress = "Số 45 Nguyễn Tất Thành, TP. Việt Trì, Phú Thọ",
                        IdentityNumber = "025098001234",
                        SelectedColor = "Trắng Brahminy",
                        InteriorColor = "Da Vegan Nâu Saddle",
                        PaymentPlan = "Installment",
                        RegistrationProvince = "Phú Thọ / Tỉnh khác",
                        OrderType = "StripeDeposit",
                        CarPrice = firstCar.EffectivePrice,
                        EstimatedRollingPrice = 1219680000,
                        DepositAmount = 20000000,
                        PaymentStatus = "Paid",
                        StripeSessionId = "cs_test_a1B2c3D4e5F6g7H8i9J0",
                        StripePaymentIntentId = "pi_3QAutoProStripePaid8801",
                        StripeWebhookReceivedAt = DateTime.Now.AddDays(-2),
                        OrderStatus = "DepositPaid",
                        CustomerNote = "Tôi đặt cọc giữ xe màu Trắng giao trong tuần tới, hỗ trợ hồ sơ vay Vietcombank 70%.",
                        AdminNote = "Stripe Webhook đã xác nhận cọc 20.000.000đ. Đã xuất hóa đơn cọc và giữ số VIN.",
                        CreatedAt = DateTime.Now.AddDays(-2)
                    },
                    new()
                    {
                        OrderCode = "ORD-20261103-8802",
                        CarId = secondCar.Id,
                        CustomerName = "Phạm Thu Hương",
                        CustomerPhone = "0904556677",
                        CustomerEmail = "huongpham.vt@gmail.com",
                        CustomerAddress = "Phường Nông Trang, TP. Việt Trì, Phú Thọ",
                        SelectedColor = "Đỏ Soul Red Crystal",
                        InteriorColor = "Da Nappa Đen chỉ đỏ Sport",
                        PaymentPlan = "FullPayment",
                        RegistrationProvince = "Phú Thọ / Tỉnh khác",
                        OrderType = "ConsultationOnly",
                        CarPrice = secondCar.EffectivePrice,
                        EstimatedRollingPrice = 924900000,
                        DepositAmount = 0,
                        PaymentStatus = "NotRequired",
                        OrderStatus = "ConsultationConfirmed",
                        CustomerNote = "Tư vấn giúp mình chương trình tặng bảo hiểm thân vỏ và dán phim cách nhiệt.",
                        AdminNote = "Đã gọi điện tư vấn báo giá lăn bánh chi tiết tại Phú Thọ.",
                        CreatedAt = DateTime.Now.AddDays(-1)
                    }
                };
                context.CarOrders.AddRange(orders);
                await context.SaveChangesAsync();
            }

            // Bổ sung dữ liệu đơn hàng đa tháng cho Báo cáo doanh thu nếu DB hiện có ít hơn 5 đơn
            if (await context.CarOrders.CountAsync() < 5)
            {
                var allCars = await context.Cars.ToListAsync();
                Car FindCar(string brandKey) => allCars.FirstOrDefault(c => c.Brand.Contains(brandKey)) ?? allCars.First();

                var glc = FindCar("Mercedes");
                var taycan = FindCar("Porsche");
                var everest = FindCar("Ford");
                var carnival = FindCar("Kia");
                var vf9 = allCars.FirstOrDefault(c => c.Slug.Contains("vf9")) ?? FindCar("VinFast");

                var extraOrders = new List<CarOrder>
                {
                    new()
                    {
                        OrderCode = "ORD-20260715-8601",
                        CarId = glc.Id,
                        CustomerName = "Trần Minh Quân",
                        CustomerPhone = "0912345678",
                        CustomerEmail = "quan.tran@doanhnghiep.vn",
                        CustomerAddress = "KĐT Ciputra, Tây Hồ, Hà Nội",
                        IdentityNumber = "001088012345",
                        SelectedColor = "Đen Obsidian",
                        InteriorColor = "Da Nappa Nâu Sienna",
                        PaymentPlan = "FullPayment",
                        RegistrationProvince = "Hà Nội",
                        OrderType = "StripeDeposit",
                        CarPrice = glc.EffectivePrice,
                        EstimatedRollingPrice = glc.EffectivePrice * 1.12m,
                        DepositAmount = glc.DepositAmount,
                        PaymentStatus = "Paid",
                        StripeSessionId = "cs_test_glc300_paid_07",
                        StripePaymentIntentId = "pi_3QAutoProGlc300",
                        StripeWebhookReceivedAt = DateTime.Now.AddMonths(-4),
                        OrderStatus = "Completed",
                        CustomerNote = "Xuất hóa đơn VAT công ty, giao xe tại Hà Nội.",
                        AdminNote = "Đã hoàn tất bàn giao xe và bấm biển 30K.",
                        CreatedAt = DateTime.Now.AddMonths(-4)
                    },
                    new()
                    {
                        OrderCode = "ORD-20260812-8605",
                        CarId = everest.Id,
                        CustomerName = "Nguyễn Hoàng Long",
                        CustomerPhone = "0988776655",
                        CustomerEmail = "long.nh@gmail.com",
                        CustomerAddress = "Phường Gia Cẩm, TP. Việt Trì, Phú Thọ",
                        IdentityNumber = "025090005678",
                        SelectedColor = "Trắng Tuyết",
                        InteriorColor = "Da Nappa Đen Platinum",
                        PaymentPlan = "Installment",
                        RegistrationProvince = "Phú Thọ / Tỉnh khác",
                        OrderType = "StripeDeposit",
                        CarPrice = everest.EffectivePrice,
                        EstimatedRollingPrice = everest.EffectivePrice * 1.10m,
                        DepositAmount = everest.DepositAmount,
                        PaymentStatus = "Paid",
                        StripeSessionId = "cs_test_everest_paid_08",
                        StripePaymentIntentId = "pi_3QAutoProEverest",
                        StripeWebhookReceivedAt = DateTime.Now.AddMonths(-3),
                        OrderStatus = "Completed",
                        CustomerNote = "Hỗ trợ trả góp BIDV 65% trong 5 năm.",
                        AdminNote = "Ngân hàng đã giải ngân 100%, đã bàn giao xe tại Showroom Việt Trì.",
                        CreatedAt = DateTime.Now.AddMonths(-3)
                    },
                    new()
                    {
                        OrderCode = "ORD-20260918-8710",
                        CarId = carnival.Id,
                        CustomerName = "Đỗ Thị Mai Anh",
                        CustomerPhone = "0933221100",
                        CustomerEmail = "maianh.do@luxurytravel.vn",
                        CustomerAddress = "Quận Cầu Giấy, TP. Hà Nội",
                        IdentityNumber = "001192009876",
                        SelectedColor = "Trắng Glacial",
                        InteriorColor = "Da Nâu Taupe",
                        PaymentPlan = "Installment",
                        RegistrationProvince = "Hà Nội",
                        OrderType = "StripeDeposit",
                        CarPrice = carnival.EffectivePrice,
                        EstimatedRollingPrice = carnival.EffectivePrice * 1.12m,
                        DepositAmount = carnival.DepositAmount,
                        PaymentStatus = "Paid",
                        StripeSessionId = "cs_test_carnival_paid_09",
                        StripePaymentIntentId = "pi_3QAutoProCarnival",
                        StripeWebhookReceivedAt = DateTime.Now.AddMonths(-2),
                        OrderStatus = "Completed",
                        CustomerNote = "Mua xe phục vụ đưa đón chuyên gia VIP.",
                        AdminNote = "Đã hoàn tất đăng ký và bàn giao xe.",
                        CreatedAt = DateTime.Now.AddMonths(-2)
                    },
                    new()
                    {
                        OrderCode = "ORD-20261009-8755",
                        CarId = vf9.Id,
                        CustomerName = "Vương Đình Thái",
                        CustomerPhone = "0944556688",
                        CustomerEmail = "thai.vuong@viettri-corp.vn",
                        CustomerAddress = "Đại lộ Hùng Vương, TP. Việt Trì, Phú Thọ",
                        IdentityNumber = "025085004321",
                        SelectedColor = "Đen Huyền Bí",
                        InteriorColor = "Da Nappa Nâu Saddle",
                        PaymentPlan = "FullPayment",
                        RegistrationProvince = "Phú Thọ / Tỉnh khác",
                        OrderType = "StripeDeposit",
                        CarPrice = vf9.EffectivePrice,
                        EstimatedRollingPrice = vf9.EffectivePrice + 2500000,
                        DepositAmount = vf9.DepositAmount,
                        PaymentStatus = "Paid",
                        StripeSessionId = "cs_test_vf9_paid_10",
                        StripePaymentIntentId = "pi_3QAutoProVf9",
                        StripeWebhookReceivedAt = DateTime.Now.AddMonths(-1).AddDays(-5),
                        OrderStatus = "Completed",
                        CustomerNote = "Bản 6 chỗ Captain Seat, miễn 100% lệ phí trước bạ EV.",
                        AdminNote = "Đã bàn giao xe và kích hoạt gói sạc pin ưu đãi.",
                        CreatedAt = DateTime.Now.AddMonths(-1).AddDays(-5)
                    },
                    new()
                    {
                        OrderCode = "ORD-20261024-8789",
                        CarId = taycan.Id,
                        CustomerName = "Hoàng Gia Bảo",
                        CustomerPhone = "0909999888",
                        CustomerEmail = "giabao.holding@gmail.com",
                        CustomerAddress = "Khu đô thị Sala, TP. Thủ Đức, TP.HCM",
                        IdentityNumber = "079091008888",
                        SelectedColor = "Xanh Frozen Blue",
                        InteriorColor = "Da Club Leather Olea",
                        PaymentPlan = "FullPayment",
                        RegistrationProvince = "TP. Hồ Chí Minh",
                        OrderType = "StripeDeposit",
                        CarPrice = taycan.EffectivePrice,
                        EstimatedRollingPrice = taycan.EffectivePrice + 22500000,
                        DepositAmount = taycan.DepositAmount,
                        PaymentStatus = "Paid",
                        StripeSessionId = "cs_test_taycan_paid_10",
                        StripePaymentIntentId = "pi_3QAutoProTaycan",
                        StripeWebhookReceivedAt = DateTime.Now.AddDays(-11),
                        OrderStatus = "ProcessingDelivery",
                        CustomerNote = "Vận chuyển xe lồng chuyên dụng vào Showroom Quận 7.",
                        AdminNote = "Đã thu cọc 100 triệu qua Stripe, đang chuẩn bị lễ bàn giao xe VIP.",
                        CreatedAt = DateTime.Now.AddDays(-11)
                    }
                };

                context.CarOrders.AddRange(extraOrders);
                await context.SaveChangesAsync();
            }

            if (!await context.TestDriveBookings.AnyAsync())
            {
                var vf8 = await context.Cars.FirstAsync(c => c.Slug == "vinfast-vf8-plus-awd-2026");
                var glc = await context.Cars.FirstAsync(c => c.Slug == "mercedes-benz-glc-300-4matic-2026");

                context.TestDriveBookings.AddRange(
                    new TestDriveBooking
                    {
                        BookingCode = "TD-20261104-101",
                        CarId = vf8.Id,
                        CustomerName = "Nguyễn Trọng Nghĩa",
                        CustomerPhone = "0966112233",
                        CustomerEmail = "nghia.nguyen@gmail.com",
                        PreferredDate = DateTime.Today.AddDays(2),
                        PreferredTimeSlot = "09:00 - 10:30 (Buổi sáng)",
                        ShowroomLocation = "Showroom AutoPro Việt Trì - Đại lộ Hùng Vương, Phú Thọ",
                        DriverLicenseNumber = "250192883412 (Hạng B2)",
                        Note = "Muốn trải nghiệm tính năng hỗ trợ lái ADAS và khả năng tăng tốc.",
                        Status = "Confirmed",
                        AdminNote = "Đã chuẩn bị xe demo biển 19A-888.99"
                    },
                    new TestDriveBooking
                    {
                        BookingCode = "TD-20261104-102",
                        CarId = glc.Id,
                        CustomerName = "Đặng Quốc Việt",
                        CustomerPhone = "0918998877",
                        CustomerEmail = "viet.dang@gmail.com",
                        PreferredDate = DateTime.Today.AddDays(3),
                        PreferredTimeSlot = "14:30 - 16:00 (Buổi chiều)",
                        ShowroomLocation = "Showroom AutoPro Hà Nội - Phạm Hùng, Nam Từ Liêm",
                        DriverLicenseNumber = "010293847561 (Hạng B2)",
                        Note = "Tôi đi cùng gia đình 4 người để thử độ êm hàng ghế sau.",
                        Status = "Pending"
                    }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.ServiceBookings.AnyAsync())
            {
                context.ServiceBookings.AddRange(
                    new ServiceBooking
                    {
                        ServiceCode = "SV-20261104-201",
                        CustomerName = "Vũ Minh Đức",
                        CustomerPhone = "0983445566",
                        CustomerEmail = "ducvu.pt@gmail.com",
                        CarModel = "Mazda CX-5 2.0 Premium 2024",
                        LicensePlate = "19A-567.89",
                        CurrentMileage = 20000,
                        ServiceType = "Bảo dưỡng định kỳ cấp 20.000 km",
                        AppointmentDate = DateTime.Today.AddDays(1),
                        AppointmentTimeSlot = "08:00 - 09:30",
                        ShowroomLocation = "Xưởng Dịch vụ 3S AutoPro Việt Trì - Phú Thọ",
                        SymptomDescription = "Thay dầu máy, lọc dầu, vệ sinh lọc gió điều hòa và đảo lốp cân bằng động.",
                        Status = "Confirmed",
                        EstimatedCost = 2850000,
                        AdminNote = "Đã đặt khoang bảo dưỡng nhanh số 02."
                    }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.NewsArticles.AnyAsync())
            {
                context.NewsArticles.AddRange(
                    new NewsArticle
                    {
                        Title = "Chính sách ưu đãi lệ phí trước bạ và xu hướng chọn mua SUV điện năm 2026",
                        Slug = "chinh-sach-uu-dai-le-phi-truoc-ba-suv-dien-2026",
                        Category = "Tin thị trường",
                        Summary = "Phân tích chi phí lăn bánh thực tế giữa xe ô tô điện EV (0% trước bạ) và xe xăng truyền thống, giúp khách hàng tiết kiệm hàng trăm triệu đồng.",
                        Content = "<p>Năm 2026 đánh dấu bước chuyển mình mạnh mẽ của thị trường ô tô Việt Nam khi hạ tầng trạm sạc phủ rộng khắp 63 tỉnh thành. Đặc biệt, chính sách miễn 100% lệ phí trước bạ đối với ô tô điện chạy pin tiếp tục giúp người mua tiết kiệm từ 80 đến hơn 200 triệu đồng chi phí lăn bánh.</p><p>Tại <strong>AutoPro Showroom</strong>, khách hàng có thể sử dụng trực tiếp công cụ Dự toán chi phí lăn bánh để so sánh trực quan từng khoản thuế, phí trước khi quyết định đặt cọc.</p>",
                        ThumbnailUrl = "https://images.unsplash.com/photo-1593941707882-a5bba14938c7?auto=format&fit=crop&w=900&q=80",
                        Author = "TS. Nguyễn Quốc Khánh & Ban Biên Tập",
                        ViewCount = 640,
                        IsFeatured = true,
                        IsPublished = true,
                        PublishedAt = DateTime.Now.AddDays(-5)
                    },
                    new NewsArticle
                    {
                        Title = "Hướng dẫn đặt cọc mua xe trực tuyến an toàn qua cổng Stripe Checkout tại AutoPro",
                        Slug = "huong-dan-dat-coc-mua-xe-truc-tuyen-qua-stripe-checkout",
                        Category = "Kinh nghiệm mua xe",
                        Summary = "Quy trình 3 bước đặt giữ xe ưu đãi và thanh toán tiền cọc trực tuyến qua Stripe với xác nhận Webhook và biên nhận Email tự động tức thì.",
                        Content = "<p>Nhằm mang đến trải nghiệm thương mại điện tử hiện đại và minh bạch nhất trong ngành ô tô, AutoPro tích hợp cổng thanh toán quốc tế <strong>Stripe Checkout</strong>.</p><ul><li>Bước 1: Chọn mẫu xe, màu ngoại thất/nội thất và khu vực đăng ký biển số.</li><li>Bước 2: Chọn hình thức Đặt cọc trực tuyến qua Stripe (hoặc Tư vấn không cọc).</li><li>Bước 3: Hệ thống xử lý Webhook tự động cập nhật trạng thái đơn hàng sang <strong>Đã đặt cọc (DepositPaid)</strong> và gửi Email biên nhận điện tử ngay lập tức.</li></ul>",
                        ThumbnailUrl = "https://images.unsplash.com/photo-1560958089-b8a1929cea89?auto=format&fit=crop&w=900&q=80",
                        Author = "Nguyễn Đức Hùng",
                        ViewCount = 520,
                        IsFeatured = true,
                        IsPublished = true,
                        PublishedAt = DateTime.Now.AddDays(-3)
                    },
                    new NewsArticle
                    {
                        Title = "So sánh chi tiết Mercedes-Benz GLC 300 4MATIC và BMW X3: Đâu là lựa chọn tối ưu?",
                        Slug = "so-sanh-chi-tiet-mercedes-glc300-va-bmw-x3",
                        Category = "Đánh giá xe",
                        Summary = "Đặt lên bàn cân hai mẫu SUV hạng sang Đức được ưa chuộng nhất về thiết kế, tiện nghi nội thất, công nghệ an toàn và khả năng vận hành.",
                        Content = "<p>Trong phân khúc SUV hạng sang cỡ trung, Mercedes-Benz GLC 300 4MATIC thế hệ X254 chinh phục khách hàng bởi sự hào nhoáng của nội thất MBUX và âm thanh Burmester 3D, trong khi các dòng xe BMW lại ghi điểm nhờ cảm giác lái sắc sảo.</p>",
                        ThumbnailUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=900&q=80",
                        Author = "Ban Biên Tập AutoPro",
                        ViewCount = 810,
                        IsFeatured = true,
                        IsPublished = true,
                        PublishedAt = DateTime.Now.AddDays(-1)
                    }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.FaqItems.AnyAsync())
            {
                context.FaqItems.AddRange(
                    new FaqItem
                    {
                        Category = "Mua xe & Đặt cọc Stripe",
                        Question = "Tôi đặt xe trên website thì có bắt buộc phải đặt cọc ngay không?",
                        Answer = "Không bắt buộc. Website hỗ trợ 2 hình thức linh hoạt: (1) Yêu cầu tư vấn & giữ thông tin ưu đãi (Không cần đặt cọc) và (2) Đặt cọc trực tuyến qua cổng thanh toán quốc tế Stripe Checkout để khóa ngay suất xe giao sớm và ưu đãi tiền mặt.",
                        DisplayOrder = 1
                    },
                    new FaqItem
                    {
                        Category = "Mua xe & Đặt cọc Stripe",
                        Question = "Sau khi thanh toán cọc qua Stripe Checkout, bao lâu đơn hàng được xác nhận?",
                        Answer = "Ngay sau khi giao dịch hoàn tất trên Stripe Checkout, hệ thống Webhook của website sẽ tự động cập nhật trạng thái đơn hàng thành 'Đã đặt cọc (DepositPaid)' chỉ trong 1-2 giây và gửi Email biên nhận xác nhận tự động tới hộp thư của quý khách.",
                        DisplayOrder = 2
                    },
                    new FaqItem
                    {
                        Category = "Thủ tục trả góp",
                        Question = "Mua xe trả góp cần trả trước tối thiểu bao nhiêu % và thủ tục gồm những gì?",
                        Answer = "Quý khách chỉ cần trả trước từ 15% - 20% giá trị xe (tức hỗ trợ vay tới 80% - 85% trong thời gian tối đa 8 năm). Hồ sơ cá nhân chỉ cần CCCD gắn chip, giấy xác nhận tình trạng hôn nhân và sao kê thu nhập. Quý khách có thể tính chi tiết lịch trả góp từng tháng tại trang 'Dự toán chi phí'.",
                        DisplayOrder = 3
                    },
                    new FaqItem
                    {
                        Category = "Đăng ký lái thử",
                        Question = "Tôi muốn đăng ký lái thử xe tại Showroom Việt Trì cần chuẩn bị gì?",
                        Answer = "Quý khách chỉ cần điền form tại mục 'Đăng ký lái thử' trên website, chọn mẫu xe và khung giờ mong muốn. Hệ thống sẽ gửi email xác nhận lịch hẹn tự động. Khi đến Showroom, quý khách vui lòng mang theo CCCD và Giấy phép lái xe hạng B1/B2 còn hiệu lực.",
                        DisplayOrder = 4
                    },
                    new FaqItem
                    {
                        Category = "Bảo hành & Bảo dưỡng",
                        Question = "Chế độ bảo hành xe mua tại AutoPro Showroom như thế nào?",
                        Answer = "100% xe phân phối tại AutoPro được hưởng chế độ bảo hành chính hãng từ 3 năm (100.000 km) đến 10 năm (200.000 km đối với xe điện VinFast). Quý khách có thể đặt lịch bảo dưỡng trực tuyến tại mục 'Dịch vụ 3S' để được ưu tiên tiếp nhận không phải chờ đợi.",
                        DisplayOrder = 5
                    }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.EmailLogs.AnyAsync())
            {
                context.EmailLogs.Add(new EmailLog
                {
                    ToEmail = "khachhang@gmail.com",
                    ToName = "Lê Hoàng Nam",
                    Subject = "[AutoPro Showroom] Xác nhận thanh toán đặt cọc thành công - Đơn #ORD-20261101-8801",
                    BodyHtml = "<div style='padding:16px;font-family:Arial'><h4>Biên nhận đặt cọc Stripe Checkout #ORD-20261101-8801</h4><p>Khách hàng: Lê Hoàng Nam - Mẫu xe: VinFast VF 8 Plus AWD 2026 - Số tiền cọc: 20,000,000 VNĐ (Đã thanh toán qua Stripe Webhook).</p></div>",
                    EmailType = "StripeDepositReceipt",
                    ReferenceCode = "ORD-20261101-8801",
                    IsSuccess = true,
                    StatusMessage = "Đã gửi xác nhận tự động khi nhận sự kiện Stripe Webhook checkout.session.completed",
                    SentAt = DateTime.Now.AddDays(-2)
                });
                await context.SaveChangesAsync();
            }
        }
    }
}

