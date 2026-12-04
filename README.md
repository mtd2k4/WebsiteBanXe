# Website Quản Lý Bán Xe Ô Tô Trực Tuyến – AutoPro Showroom 3S

![.NET 8.0](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?logo=dotnet)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC%208.0-5C2D91)
![EF Core](https://img.shields.io/badge/EF%20Core-8.0.11-0078D4)
![SQL Server](https://img.shields.io/badge/Database-Microsoft%20SQL%20Server-CC2927?logo=microsoftsqlserver)
![Stripe](https://img.shields.io/badge/Payment-Stripe.net%20SDK%20v53.1-635BFF?logo=stripe)
![Bootstrap 5](https://img.shields.io/badge/Frontend-Bootstrap%205-7952B3?logo=bootstrap)

Hệ thống phần mềm quản lý trưng bày, tư vấn tài chính, đăng ký lái thử, đặt lịch bảo dưỡng và thanh toán đặt cọc mua xe ô tô trực tuyến theo mô hình đại lý tiêu chuẩn **3S (Sales – Service – Spare parts)**, được xây dựng trên nền tảng **ASP.NET Core 8.0 MVC** và **Microsoft SQL Server**.

---

## Mục lục
1. [Tính năng chính](#1-tính-năng-chính)
2. [Công nghệ sử dụng](#2-công-nghệ-sử-dụng)
3. [Cấu trúc thư mục dự án](#3-cấu-trúc-thư-mục-dự-án)
4. [Thiết kế Cơ sở dữ liệu](#4-thiết-kế-cơ-sở-dữ-liệu)
5. [Hướng dẫn cài đặt & Khởi chạy (kể cả trên máy mới)](#5-hướng-dẫn-cài-đặt--khởi-chạy-kể-cả-trên-máy-mới)
6. [Cấu hình Thanh toán Stripe & Gửi mail SMTP](#6-cấu-hình-thanh-toán-stripe--gửi-mail-smtp)
7. [Tài khoản thử nghiệm mặc định](#7-tài-khoản-thử-nghiệm-mặc-định)
8. [Danh mục đường dẫn (Routes) chính](#8-danh-mục-đường-dẫn-routes-chính)
9. [Xử lý lỗi thường gặp khi cài trên máy khác](#9-xử-lý-lỗi-thường-gặp-khi-cài-trên-máy-khác)

---

## 1. Tính năng chính

### A. Phân hệ Khách hàng (Storefront & My Garage)
- **Trang chủ & Tìm kiếm nhanh (`/`)**: Hiển thị banner xe tiêu điểm, danh mục 6 phân khúc ô tô, các mẫu xe nổi bật, bộ lọc tìm kiếm nhanh, tin tức thị trường và câu hỏi thường gặp (FAQ).
- **Danh mục & Lọc xe đa tiêu chí (`/Cars`)**: Tìm kiếm theo từ khóa, lọc kết hợp theo phân khúc, thương hiệu, tầm giá, loại nhiên liệu (Xăng, Dầu, Hybrid, Điện EV), hộp số, số chỗ ngồi, sắp xếp theo giá/năm sản xuất và phân trang.
- **Chi tiết xe 3 lớp hình ảnh (`/Cars/Details/{id}`)**: Hiển thị ảnh đại diện (*Thumbnail*), ảnh bìa (*Banner*) và bộ sưu tập ảnh (*Gallery*) phân loại theo Ngoại thất, Nội thất, Khoang lái; bảng thông số kỹ thuật chi tiết và tạm tính chi phí lăn bánh nhanh.
- **So sánh thông số kỹ thuật (`/Cars/Compare`)**: Đối chiếu trực quan song song tối đa **3 mẫu xe**, hỗ trợ lọc điểm khác biệt và tự động đánh dấu thông số nổi bật.
- **Dự toán chi phí lăn bánh & Bảng trả góp (`/Home/CostEstimator`)**:
  - Bóc tách chi tiết lệ phí trước bạ theo từng khu vực (Hà Nội 12%, TP.HCM/Tỉnh 10%, tự động áp dụng **0% lệ phí trước bạ cho xe ô tô điện EV**), phí biển số, phí đăng kiểm, phí bảo trì đường bộ và bảo hiểm.
  - Tính toán khoản vay ngân hàng và sinh bảng kế hoạch trả góp hàng tháng theo phương pháp **dư nợ giảm dần**.
- **Đặt xe 2 hình thức & Cổng thanh toán Stripe Checkout (`/Orders/Create`)**:
  1. *Yêu cầu tư vấn & giữ xe (Không đặt cọc)*: Ghi nhận yêu cầu giữ chỗ và gửi email xác nhận tự động.
  2. *Đặt cọc trực tuyến qua Stripe Checkout*: Khởi tạo phiên thanh toán (`Checkout Session`) qua `Stripe.net SDK` và tự động chuyển hướng sang `checkout.stripe.com` (kèm chế độ Sandbox tích hợp sẵn khi chưa nhập API Key); đối soát trạng thái tự động qua sự kiện Webhook (`POST /api/stripe/webhook`).
- **Mẫu Hợp đồng Đặt cọc Điện tử A4/PDF (`/Orders/Contract`)**: Tự động sinh biểu mẫu hợp đồng đặt cọc khổ A4 sẵn sàng in/xuất PDF, tích hợp hàm đọc số tiền đặt cọc sang chữ tiếng Việt.
- **Đăng ký lái thử & Đặt hẹn dịch vụ 3S (`/TestDrives`, `/Home/Services`)**: Đặt lịch trải nghiệm lái thử theo khung giờ/hạng GPLX và đặt lịch bảo dưỡng định kỳ, sửa chữa theo biển số xe & số km vận hành.
- **Hồ sơ cá nhân & My Garage (`/Account/Profile`)**: Theo dõi tiến độ đơn đặt xe, xem hợp đồng đặt cọc, quản lý/hủy lịch lái thử & lịch bảo dưỡng đang chờ duyệt, cập nhật hồ sơ và đổi mật khẩu.
- **Tiện ích tương tác trực tuyến**: Cửa sổ **Live Chat** tư vấn tự động gợi ý thẻ xe trực tiếp từ CSDL SQL Server (`/api/chat/suggest`), trang tra cứu đơn hàng/lịch hẹn không cần đăng nhập (`/Orders/Track`) và nút cuộn về đầu trang hiển thị vòng tiến trình SVG.

### B. Phân hệ Quản trị (`/Admin` – Phân quyền `Role = "Admin"`)
- **Bảng điều khiển điều hành (`/Admin`)**: Thống kê KPI tổng giá trị đơn hàng, thực thu tiền cọc qua Stripe, tồn kho xe, lịch hẹn chờ duyệt và nhật ký email mới nhất.
- **Báo cáo & Phân tích doanh thu (`/Admin/RevenueReport`)**: Lọc báo cáo theo kỳ thời gian/hãng xe/loại đơn, trực quan hóa bằng biểu đồ `Chart.js` (doanh thu 6 tháng, tỷ trọng theo hãng) và xuất báo cáo ra tệp **CSV/Excel**.
- **Quản lý sản phẩm**: CRUD Danh mục phân khúc (`/Admin/Categories`), Kho xe ô tô và quản lý Bộ sưu tập ảnh `CarImages` (`/Admin/Cars`) có phân trang.
- **Quản lý giao dịch & lịch hẹn 3S**: Quản lý đơn đặt xe & đối soát giao dịch Stripe (`/Admin/Orders`), duyệt lịch hẹn lái thử (`/Admin/TestDrives`), cập nhật trạng thái & chi phí dự kiến xưởng dịch vụ (`/Admin/ServiceBookings`).
- **Quản lý người dùng & nội dung**: Quản lý tài khoản/phân quyền (`/Admin/Customers`), Tin tức & FAQ (`/Admin/News`), Yêu cầu liên hệ tư vấn (`/Admin/Contacts`).
- **Nhật ký Email & Cấu hình hệ thống động (`/Admin/EmailLogs`, `/Admin/Settings`)**: Tra cứu toàn bộ lịch sử thư xác nhận đã gửi; cập nhật trực tiếp thông tin Showroom, cặp khóa Stripe API và tài khoản máy chủ SMTP (có nút gửi email kiểm thử trực tiếp).

---

## 2. Công nghệ sử dụng

| Tầng thành phần | Công nghệ / Thư viện | Phiên bản / Ghi chú |
| :--- | :--- | :--- |
| **Nền tảng & Ngôn ngữ** | ASP.NET Core MVC, C# 12 | `.NET 8.0` (LTS) |
| **Truy cập dữ liệu (ORM)** | Entity Framework Core SQL Server | `8.0.11` (Code-First Migrations & Seed Data) |
| **Hệ quản trị CSDL** | Microsoft SQL Server | SQL Server Express / Developer / LocalDB |
| **Cổng thanh toán** | Stripe Checkout & Webhooks (`Stripe.net`) | `53.1.0` (Test Mode / Sandbox) |
| **Dịch vụ Email** | `System.Net.Mail.SmtpClient` | Giao thức SMTP qua TLS/SSL (Port 587) |
| **Xác thực & Bảo mật** | Cookie Authentication & Role Authorization | RBAC (`Admin`, `Staff`, `Customer`), Anti-CSRF |
| **Giao diện (Frontend)** | Razor Views, Bootstrap 5, Bootstrap Icons | Kết hợp `Chart.js` & `SweetAlert2` |

---

## 3. Cấu trúc thư mục dự án

```text
WebsiteBanXe/
├── Controllers/                # Các Controller điều phối luồng MVC & API
│   ├── HomeController.cs       # Trang chủ, Dự toán chi phí, Dịch vụ 3S, Tin tức, FAQ, Live Chat API
│   ├── CarsController.cs       # Danh mục xe, Bộ lọc đa tiêu chí, Chi tiết xe, So sánh xe
│   ├── OrdersController.cs     # Đặt xe, Tích hợp Stripe Checkout, Webhook, Hợp đồng PDF, Tra cứu
│   ├── TestDrivesController.cs # Đăng ký lịch hẹn lái thử xe
│   ├── AccountController.cs    # Đăng nhập, Đăng ký, Phân quyền, Hồ sơ My Garage
│   └── AdminController.cs      # 12 mô-đun quản trị hệ thống & Báo cáo doanh thu (/Admin)
├── Data/
│   ├── ApplicationDbContext.cs # Cấu hình DbContext, Fluent API & Khóa ngoại
│   └── DbInitializer.cs        # Tự động chạy Migration & khởi tạo dữ liệu mẫu (Seed Data)
├── Migrations/                 # Lịch sử khởi tạo lược đồ CSDL EF Core Code-First
├── Models/
│   ├── Entities.cs             # 11 lớp thực thể ánh xạ các bảng SQL Server
│   └── ViewModels.cs           # Các lớp ViewModel phục vụ giao diện, bộ lọc, báo cáo, phân trang
├── Services/
│   ├── CarCostService.cs       # Nghiệp vụ tính giá lăn bánh theo tỉnh & lịch trả góp dư nợ giảm dần
│   ├── StripePaymentService.cs # Nghiệp vụ tạo phiên Stripe Checkout, đối soát & lưu cấu hình khóa
│   └── EmailService.cs         # Nghiệp vụ gửi email HTML tự động qua SMTP & ghi bảng EmailLogs
├── Views/                      # Giao diện Razor (.cshtml) tách biệt Storefront, Auth và Admin
├── wwwroot/                    # Tài nguyên tĩnh (CSS, JS, logo hãng xe, thư viện client)
├── appsettings.json            # Cấu hình chuỗi kết nối SQL Server mặc định
└── Program.cs                  # Cấu hình Dependency Injection, Middleware Pipeline & Khởi tạo DB
```

---

## 4. Thiết kế Cơ sở dữ liệu

Cơ sở dữ liệu **`WebsiteBanXeCarSaleDb`** gồm **11 bảng** được tự động khởi tạo và nạp dữ liệu mẫu ngay lần chạy đầu tiên thông qua `DbInitializer.InitializeAsync()`:

1. **`Categories`**: Danh mục 6 phân khúc xe ô tô (*SUV & Crossover, Sedan, Xe điện EV, MPV, Bán tải, Thể thao*).
2. **`Cars`**: Thông tin chi tiết xe, giá bán, mức tiền đặt cọc, tồn kho, ảnh đại diện/banner và thông số kỹ thuật.
3. **`CarImages`**: Bộ sưu tập ảnh chi tiết theo góc chụp (*Ngoại thất, Nội thất, Khoang lái*).
4. **`Users`**: Tài khoản người dùng và vai trò phân quyền (`Admin`, `Staff`, `Customer`).
5. **`CarOrders`**: Đơn đặt mua xe (Tư vấn hoặc Đặt cọc), mã phiên `StripeSessionId`, trạng thái thanh toán và giao xe.
6. **`TestDriveBookings`**: Phiếu đăng ký lịch hẹn lái thử xe tại Showroom.
7. **`ServiceBookings`**: Phiếu đặt lịch hẹn bảo dưỡng định kỳ và sửa chữa xưởng dịch vụ 3S.
8. **`NewsArticles`**: Bài viết tin tức thị trường ô tô và ưu đãi.
9. **`FaqItems`**: Danh sách câu hỏi thường gặp.
10. **`ContactMessages`**: Yêu cầu liên hệ tư vấn từ khách hàng.
11. **`SiteSettings` & `EmailLogs`**: Bảng lưu tham số cấu hình động (thông tin đại lý, Stripe, SMTP) và nhật ký gửi email.

---

## 5. Hướng dẫn cài đặt & Khởi chạy (kể cả trên máy mới)

### Yêu cầu môi trường
- **.NET 8.0 SDK** trở lên (hoặc **Visual Studio 2022** v17.8+ có cài workload *ASP.NET and web development*).
- **Microsoft SQL Server** (bản Express, Developer, Standard hoặc **SQL Server LocalDB** đi kèm sẵn với Visual Studio).

### Bước 1: Clone mã nguồn về máy
```bash
git clone https://github.com/mtd2k4/WebsiteBanXe.git
cd WebsiteBanXe
```

### Bước 2: Kiểm tra chuỗi kết nối SQL Server trong `appsettings.json`
Mở tệp `appsettings.json` và chỉnh lại giá trị `Server=...` trong `DefaultConnection` cho khớp với SQL Server trên máy của bạn *(lưu ý dùng **2 dấu gạch chéo ngược `\\`** trong file JSON)*:

- **Trường hợp 1 – Máy cài SQL Server Express (mặc định của dự án):**
  ```json
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=WebsiteBanXeCarSaleDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  ```
- **Trường hợp 2 – Máy chỉ cài Visual Studio (dùng LocalDB có sẵn, không cần cài thêm SQL Server):**
  ```json
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=WebsiteBanXeCarSaleDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  ```
- **Trường hợp 3 – Máy cài SQL Server bản mặc định (Default Instance):**
  ```json
  "DefaultConnection": "Server=localhost;Database=WebsiteBanXeCarSaleDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  ```

### Bước 3: Cấp chứng chỉ HTTPS phát triển (chỉ cần làm 1 lần trên máy mới)
Mở Terminal / PowerShell và chạy lệnh:
```bash
dotnet dev-certs https --trust
```

### Bước 4: Biên dịch và chạy ứng dụng
Bạn có thể mở `WebsiteBanXe.sln` bằng **Visual Studio 2022** rồi nhấn **`F5`**, hoặc chạy bằng dòng lệnh tại thư mục gốc dự án:
```bash
dotnet run
```
> **Lưu ý:** Không cần gõ lệnh `Update-Database` thủ công. Ngay khi khởi động lần đầu, hệ thống sẽ **tự động chạy Migration tạo CSDL `WebsiteBanXeCarSaleDb`** và nạp sẵn dữ liệu mẫu (12 mẫu xe, bộ sưu tập ảnh, đơn hàng mẫu và các tài khoản demo).

---

## 6. Cấu hình Thanh toán Stripe & Gửi mail SMTP

Để đảm bảo an toàn bảo mật và không bị **GitHub Push Protection** chặn khóa bí mật, các khóa API cá nhân không lưu trực tiếp trên kho Git công khai. Bạn có thể cấu hình theo **1 trong 2 cách**:

### Cách 1: Cấu hình qua file cục bộ `appsettings.Development.json`
Tạo tệp `appsettings.Development.json` tại thư mục gốc dự án (tệp này đã được khai báo trong `.gitignore` nên không bị đẩy lên Git):
```json
{
  "Stripe": {
    "PublishableKey": "pk_test_...",
    "SecretKey": "sk_test_...",
    "WebhookSecret": "whsec_...",
    "Currency": "vnd"
  }
}
```

### Cách 2: Cấu hình trực tiếp trên giao diện Quản trị (`/Admin/Settings`)
1. Đăng nhập tài khoản Quản trị viên (`admin@autopro.vn` / `Admin@123`).
2. Truy cập trang **Cấu hình hệ thống** tại đường dẫn `/Admin/Settings`.
3. Nhập cặp khóa **Stripe** (`pk_test_...` / `sk_test_...`) hoặc thông tin **SMTP Gmail App Password** (`smtp.gmail.com`, cổng `587`) và nhấn **Lưu Toàn Bộ Cấu Hình**.

### Thông tin Thẻ kiểm thử quốc tế của Stripe (Test Mode)
Khi chuyển hướng sang cổng `checkout.stripe.com` (hoặc dùng chế độ Sandbox dự phòng), sử dụng thẻ kiểm thử tiêu chuẩn sau:
- **Số thẻ**: `4242 4242 4242 4242`
- **Ngày hết hạn**: Tháng/năm bất kỳ trong tương lai (VD: `12/28`)
- **Mã CVC**: 3 chữ số bất kỳ (VD: `424`)

---

## 7. Tài khoản thử nghiệm mặc định

Hệ thống tự động khởi tạo sẵn 3 tài khoản mẫu để kiểm thử phân quyền:

| Vai trò | Email đăng nhập | Mật khẩu | Phạm vi quyền hạn |
| :--- | :--- | :--- | :--- |
| **Quản trị viên (`Admin`)** | `admin@autopro.vn` | `Admin@123` | Toàn quyền truy cập khu quản trị `/Admin` và giao diện khách hàng |
| **Nhân viên (`Staff`)** | `staff@autopro.vn` | `Staff@123` | Tài khoản nhân viên tư vấn bán hàng |
| **Khách hàng (`Customer`)** | `khachhang@gmail.com` | `123456` | Đặt xe, đặt lịch hẹn, quản lý My Garage (bị chặn khi vào `/Admin`) |

---

## 8. Danh mục đường dẫn (Routes) chính

| Phân hệ | Đường dẫn URL | Chức năng |
| :--- | :--- | :--- |
| **Khách hàng** | `/` | Trang chủ AutoPro Showroom 3S |
| **Khách hàng** | `/Cars` | Danh mục xe, tìm kiếm, lọc đa tiêu chí & phân trang |
| **Khách hàng** | `/Cars/Details/{id}` | Chi tiết xe, bộ sưu tập ảnh & thông số kỹ thuật |
| **Khách hàng** | `/Cars/Compare` | So sánh thông số kỹ thuật tối đa 3 mẫu xe |
| **Khách hàng** | `/Home/CostEstimator` | Dự toán chi phí lăn bánh theo Tỉnh/Thành & bảng trả góp |
| **Khách hàng** | `/TestDrives` | Đăng ký lịch hẹn lái thử xe |
| **Khách hàng** | `/Home/Services` | Đặt lịch hẹn bảo dưỡng & sửa chữa dịch vụ 3S |
| **Khách hàng** | `/Orders/Create?carId={id}` | Đặt mua xe (Tư vấn hoặc Đặt cọc qua Stripe Checkout) |
| **Khách hàng** | `/Orders/Contract?orderCode=...` | Xem & in mẫu Hợp đồng Đặt cọc Điện tử (A4/PDF) |
| **Khách hàng** | `/Orders/Track` | Tra cứu trạng thái đơn đặt xe & lịch hẹn |
| **Tài khoản** | `/Account/Login`, `/Account/Profile` | Đăng nhập hệ thống & Quản lý hồ sơ My Garage |
| **Quản trị** | `/Admin` | Bảng điều khiển tổng quan (Dashboard ERP 3S) |
| **Quản trị** | `/Admin/RevenueReport` | Báo cáo phân tích doanh thu biểu đồ & xuất CSV |
| **Quản trị** | `/Admin/Cars`, `/Admin/Orders` | Quản lý kho xe, bộ sưu tập ảnh & đơn đặt cọc Stripe |
| **Quản trị** | `/Admin/Settings`, `/Admin/EmailLogs` | Cấu hình động Stripe/SMTP & Nhật ký gửi email tự động |

---

## 9. Xử lý lỗi thường gặp khi cài trên máy khác

1. **Visual Studio báo lỗi `Unable to connect to web server 'https'` ngay khi bấm chạy:**
   - **Nguyên nhân 1**: Máy mới không dùng tên SQL Server là `.\SQLEXPRESS` khiến quá trình khởi tạo DB lúc mở app bị dừng.  
     *Khắc phục*: Đổi `Server=.\\SQLEXPRESS` trong `appsettings.json` thành `Server=(localdb)\\MSSQLLocalDB` hoặc `Server=localhost` (xem [Bước 2](#bước-2-kiểm-tra-chuỗi-kết-nối-sql-server-trong-appsettingsjson)).
   - **Nguyên nhân 2**: Máy mới chưa tin cậy chứng chỉ SSL phát triển của .NET.  
     *Khắc phục*: Chạy lệnh `dotnet dev-certs https --clean` rồi `dotnet dev-certs https --trust` trong PowerShell (hoặc đổi cấu hình chạy trên thanh công cụ Visual Studio từ `https` sang `http`).
2. **Không đẩy (`git push`) được khi thêm khóa Stripe thật vào `appsettings.json`:**
   - GitHub tự động chặn mọi commit chứa chuỗi `sk_test_...` / `sk_live_...`. Hãy luôn đặt khóa Stripe trong `appsettings.Development.json` hoặc nhập trực tiếp tại trang `/Admin/Settings`.

---

## Thông tin tác giả
- **Đề tài**: Nghiên cứu xây dựng Website quản lí hệ thống bán ô tô
- **Sinh viên thực hiện**: Nguyễn Đức Hùng – Lớp TT1Đ22 – Khoa Công nghệ Thông tin, Trường Đại học Công nghiệp Việt Trì
- **Giảng viên hướng dẫn**: TS. Nguyễn Quốc Khánh
