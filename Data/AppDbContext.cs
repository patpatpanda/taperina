using Microsoft.EntityFrameworkCore;
using TaperiaBooking.Models;

namespace TaperiaBooking.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Booking>()
                .Property(b => b.Time)
                .HasConversion(
                    v => v,
                    v => TimeSpan.FromMinutes(v.TotalMinutes)
                );
        }
    }
}
