using Microsoft.EntityFrameworkCore;
using HealthTracker.API.Models;

namespace HealthTracker.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<WaterIntakeLog> WaterIntakeLogs { get; set; }
        public DbSet<CalorieLog> CalorieLogs { get; set; }
        public DbSet<StepLog> StepLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships + indexes
            modelBuilder.Entity<User>(b =>
            {
                b.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<CalorieLog>(b =>
            {
                b.HasOne(c => c.User)
                 .WithMany(u => u.CalorieLogs)
                 .HasForeignKey(c => c.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

                b.HasIndex(c => new { c.UserId, c.LogDate });
            });

            modelBuilder.Entity<StepLog>(b =>
            {
                b.HasOne(s => s.User)
                 .WithMany(u => u.StepLogs)
                 .HasForeignKey(s => s.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

                b.HasIndex(s => new { s.UserId, s.LogDate });
            });

            modelBuilder.Entity<WaterIntakeLog>(b =>
            {
                b.HasOne(w => w.User)
                 .WithMany(u => u.WaterLogs)
                 .HasForeignKey(w => w.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

                b.HasIndex(w => new { w.UserId, w.LogDate });
            });

            // Seed user
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Name = "Ali Raza",
                Email = "ali@example.com",
                CreatedAt = new DateTime(2024, 1, 1)
            });

            // Seed 30 days of water, calorie, step data
            var random = new Random(42);
            var waterLogs = new List<WaterIntakeLog>();
            var calorieLogs = new List<CalorieLog>();
            var stepLogs = new List<StepLog>();

            for (int i = 30; i >= 1; i--)
            {
                var date = DateTime.UtcNow.Date.AddDays(-i);

                waterLogs.Add(new WaterIntakeLog
                {
                    Id = 31 - i,
                    UserId = 1,
                    AmountMl = random.Next(1400, 2800),
                    LogDate = date,
                    CreatedAt = date
                });

                calorieLogs.Add(new CalorieLog
                {
                    Id = 31 - i,
                    UserId = 1,
                    CaloriesConsumed = random.Next(1600, 2400),
                    CaloriesBurned = random.Next(200, 600),
                    LogDate = date,
                    CreatedAt = date
                });

                stepLogs.Add(new StepLog
                {
                    Id = 31 - i,
                    UserId = 1,
                    Steps = random.Next(4000, 13000),
                    DistanceKm = Math.Round((decimal)(random.Next(3000, 10000)) / 1000, 2),
                    LogDate = date,
                    CreatedAt = date
                });
            }

            modelBuilder.Entity<WaterIntakeLog>().HasData(waterLogs);
            modelBuilder.Entity<CalorieLog>().HasData(calorieLogs);
            modelBuilder.Entity<StepLog>().HasData(stepLogs);
        }
    }
}
