using Microsoft.EntityFrameworkCore;
using ProductosComputo.Server.Models;

namespace ProductosComputo.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Sale> Sales => Set<Sale>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(120).IsRequired();
            e.Property(p => p.Brand).HasMaxLength(120).IsRequired();
            e.Property(p => p.Storage).HasMaxLength(120);
            e.Property(p => p.Price).HasPrecision(18,2);
        });

        modelBuilder.Entity<Sale>(e =>
        {
            e.Property(s => s.UnitPrice).HasPrecision(18,2);
            e.Property(s => s.Total).HasPrecision(18,2);
            e.HasOne(s => s.Product)
             .WithMany(p => p.Sales)
             .HasForeignKey(s => s.ProductId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
