using Microsoft.EntityFrameworkCore;
using TiendaApi.Models;

namespace TiendaApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Nombre = "Teclado mecánico", Precio = 350.00m, Stock = 12 },
            new Product { Id = 2, Nombre = "Mouse inalámbrico", Precio = 125.50m, Stock = 25 },
            new Product { Id = 3, Nombre = "Monitor 24 pulgadas", Precio = 1450.00m, Stock = 8 },
            new Product { Id = 4, Nombre = "Memoria USB 64 GB", Precio = 85.00m, Stock = 30 }
        );
    }
}
