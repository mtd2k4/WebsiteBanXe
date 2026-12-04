using Microsoft.EntityFrameworkCore;
using WebsiteBanXe.Models;

namespace WebsiteBanXe.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Car> Cars => Set<Car>();
        public DbSet<CarImage> CarImages => Set<CarImage>();
        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<CarOrder> CarOrders => Set<CarOrder>();
        public DbSet<TestDriveBooking> TestDriveBookings => Set<TestDriveBooking>();
        public DbSet<ServiceBooking> ServiceBookings => Set<ServiceBooking>();
        public DbSet<NewsArticle> NewsArticles => Set<NewsArticle>();
        public DbSet<FaqItem> FaqItems => Set<FaqItem>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
        public DbSet<EmailLog> EmailLogs => Set<EmailLog>();
        public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Slug)
                .IsUnique();

            modelBuilder.Entity<Car>()
                .HasIndex(c => c.Slug)
                .IsUnique();

            modelBuilder.Entity<Car>()
                .HasOne(c => c.Category)
                .WithMany(cat => cat.Cars)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CarImage>()
                .HasOne(img => img.Car)
                .WithMany(c => c.GalleryImages)
                .HasForeignKey(img => img.CarId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CarOrder>()
                .HasIndex(o => o.OrderCode)
                .IsUnique();

            modelBuilder.Entity<CarOrder>()
                .HasOne(o => o.Car)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TestDriveBooking>()
                .HasOne(t => t.Car)
                .WithMany(c => c.TestDrives)
                .HasForeignKey(t => t.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AppUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<SiteSetting>()
                .HasIndex(s => s.SettingKey)
                .IsUnique();
        }
    }
}

