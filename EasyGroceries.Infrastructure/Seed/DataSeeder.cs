using EasyGroceries.Infrastructure.Data;
using EasyGroceries.Domain.Entities;

namespace EasyGroceries.Infrastructure.Seed;

public static class DataSeeder
{
    public static void Seed(EasyGroceriesDbContext db)
    {
        if (db.Products.Any()) return;

        var list = new List<Product>
        {
            new Product { Name = "Shoes", Description = "Shoes", Price = 1.50m, IsPhysical = true },
            new Product { Name = "Pencil", Description = "Pencil", Price = 1.00m, IsPhysical = true },
            new Product { Name = "Rubber", Description = "Rubber", Price = 2.00m, IsPhysical = true },
            new Product { Name = "Membership", Description = "Membership", Price = 5.00m, IsPhysical = false }
        };
        db.Products.AddRange(list);
        db.SaveChanges();
    }
}
