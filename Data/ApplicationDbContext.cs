using Microsoft.EntityFrameworkCore;
using ShiftSchedulingSystem.API.Models;

namespace ShiftSchedulingSystem.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<Holiday> Holidays { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 設定索引
            modelBuilder.Entity<Shift>()
                .HasIndex(s => s.ShiftDate);

            modelBuilder.Entity<Shift>()
                .HasIndex(s => new { s.UserId, s.ShiftDate })
                .IsUnique(); // 同一天同一個員工不能重複排班

            modelBuilder.Entity<Holiday>()
                .HasIndex(h => h.HolidayDate)
                .IsUnique();

            // 種子資料 - 測試使用者
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    UserName = "manager",
                    FullName = "王經理",
                    Email = "manager@test.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Role = UserRole.Manager,
                    CreatedAt = DateTime.Now
                },
                new User
                {
                    Id = 2,
                    UserName = "employee1",
                    FullName = "張小明",
                    Email = "employee1@test.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Role = UserRole.Employee,
                    CreatedAt = DateTime.Now
                },
                new User
                {
                    Id = 3,
                    UserName = "employee2",
                    FullName = "李小華",
                    Email = "employee2@test.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Role = UserRole.Employee,
                    CreatedAt = DateTime.Now
                },
                new User
                {
                    Id = 4,
                    UserName = "employee3",
                    FullName = "陳小玲",
                    Email = "employee3@test.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Role = UserRole.Employee,
                    CreatedAt = DateTime.Now
                },
                new User
                {
                    Id = 5,
                    UserName = "employee4",
                    FullName = "林小強",
                    Email = "employee4@test.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Role = UserRole.Employee,
                    CreatedAt = DateTime.Now
                }
            );

            // 種子資料 - 2025年國定假日
            var holidays2025 = new List<Holiday>
            {
                new Holiday { Id = 1, HolidayDate = new DateTime(2025, 1, 1), HolidayName = "中華民國開國紀念日", Year = 2025 },
                new Holiday { Id = 2, HolidayDate = new DateTime(2025, 1, 27), HolidayName = "春節前夕", Year = 2025 },
                new Holiday { Id = 3, HolidayDate = new DateTime(2025, 1, 28), HolidayName = "春節", Year = 2025 },
                new Holiday { Id = 4, HolidayDate = new DateTime(2025, 1, 29), HolidayName = "春節", Year = 2025 },
                new Holiday { Id = 5, HolidayDate = new DateTime(2025, 1, 30), HolidayName = "春節", Year = 2025 },
                new Holiday { Id = 6, HolidayDate = new DateTime(2025, 2, 28), HolidayName = "和平紀念日", Year = 2025 },
                new Holiday { Id = 7, HolidayDate = new DateTime(2025, 4, 3), HolidayName = "兒童節", Year = 2025 },
                new Holiday { Id = 8, HolidayDate = new DateTime(2025, 4, 4), HolidayName = "清明節", Year = 2025 },
                new Holiday { Id = 9, HolidayDate = new DateTime(2025, 5, 31), HolidayName = "端午節", Year = 2025 },
                new Holiday { Id = 10, HolidayDate = new DateTime(2025, 10, 6), HolidayName = "中秋節", Year = 2025 },
                new Holiday { Id = 11, HolidayDate = new DateTime(2025, 10, 10), HolidayName = "國慶日", Year = 2025 }
            };

            // 2026年國定假日
            var holidays2026 = new List<Holiday>
            {
                new Holiday { Id = 12, HolidayDate = new DateTime(2026, 1, 1), HolidayName = "中華民國開國紀念日", Year = 2026 },
                new Holiday { Id = 13, HolidayDate = new DateTime(2026, 2, 16), HolidayName = "春節前夕", Year = 2026 },
                new Holiday { Id = 14, HolidayDate = new DateTime(2026, 2, 17), HolidayName = "春節", Year = 2026 },
                new Holiday { Id = 15, HolidayDate = new DateTime(2026, 2, 18), HolidayName = "春節", Year = 2026 },
                new Holiday { Id = 16, HolidayDate = new DateTime(2026, 2, 19), HolidayName = "春節", Year = 2026 },
                new Holiday { Id = 17, HolidayDate = new DateTime(2026, 2, 28), HolidayName = "和平紀念日", Year = 2026 },
                new Holiday { Id = 18, HolidayDate = new DateTime(2026, 4, 3), HolidayName = "兒童節", Year = 2026 },
                new Holiday { Id = 19, HolidayDate = new DateTime(2026, 4, 4), HolidayName = "清明節", Year = 2026 },
                new Holiday { Id = 20, HolidayDate = new DateTime(2026, 6, 19), HolidayName = "端午節", Year = 2026 },
                new Holiday { Id = 21, HolidayDate = new DateTime(2026, 9, 25), HolidayName = "中秋節", Year = 2026 },
                new Holiday { Id = 22, HolidayDate = new DateTime(2026, 10, 10), HolidayName = "國慶日", Year = 2026 }
            };

            modelBuilder.Entity<Holiday>().HasData(holidays2025.Concat(holidays2026));
        }
    }
}
