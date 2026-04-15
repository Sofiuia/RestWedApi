using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Models;

namespace RestaurantSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<RestaurantTable> Tables { get; set; }
        public DbSet<TableDetail> TableDetails { get; set; }
        public DbSet<Waiter> Waiters { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Dish> Dishes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Налаштування 1:1
            modelBuilder.Entity<RestaurantTable>()
                .HasOne(t => t.Detail)
                .WithOne(d => d.Table)
                .HasForeignKey<TableDetail>(d => d.RestaurantTableId);

            // Наповнення даними (Seeding) - 15 страв
            for (int i = 1; i <= 15; i++)
            {
                modelBuilder.Entity<Dish>().HasData(
                    new Dish { Id = i, Name = $"Dish {i}", Price = 10.50m + i }
                );
            }

            // Додамо хоча б одного офіціанта для тесту
            modelBuilder.Entity<Waiter>().HasData(
                new Waiter { Id = 1, Name = "Ivan Ivanov" }
            );
        }
    }
}