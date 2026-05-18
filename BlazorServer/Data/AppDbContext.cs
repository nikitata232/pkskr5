using BlazorServer.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorServer.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Ноутбук ASUS", Description = "15.6\", Intel Core i5, 8GB RAM", Price = 65000, Quantity = 10, Category = "Электроника" },
            new Product { Id = 2, Name = "Смартфон Samsung", Description = "6.5\", 128GB, Android 14", Price = 45000, Quantity = 25, Category = "Электроника" },
            new Product { Id = 3, Name = "Кресло офисное", Description = "Эргономичное, с поддержкой поясницы", Price = 18000, Quantity = 5, Category = "Мебель" }
        );
    }
}
