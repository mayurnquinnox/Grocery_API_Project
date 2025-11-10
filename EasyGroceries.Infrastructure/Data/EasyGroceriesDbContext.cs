using Microsoft.EntityFrameworkCore;
using EasyGroceries.Domain.Entities;

namespace EasyGroceries.Infrastructure.Data;

public class EasyGroceriesDbContext : DbContext
{
    public EasyGroceriesDbContext(DbContextOptions<EasyGroceriesDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public DbSet<ShippingInfo> ShippingInfos => Set<ShippingInfo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().HasKey(p => p.Id);
        modelBuilder.Entity<Order>().HasKey(o => o.Id);
        modelBuilder.Entity<OrderLine>().HasKey(ol => ol.Id);
        modelBuilder.Entity<ShippingInfo>().HasKey(s => s.Id);
    }
}
