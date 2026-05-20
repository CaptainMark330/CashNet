using CashNet.Models;
using Microsoft.EntityFrameworkCore;

namespace CashNet.Data
{
    public class CashNetDbContext : DbContext
    {
        public CashNetDbContext(DbContextOptions<CashNetDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed initial user
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    AccountNumber = "1001",
                    Pin = "1234",
                    Name = "John Doe",
                    Balance = 5000m
                }
            );
        }
    }
}
