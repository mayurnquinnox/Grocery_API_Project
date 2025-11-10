using EasyGroceries.Application.Interfaces;
using EasyGroceries.Domain.Entities;
using EasyGroceries.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyGroceries.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly EasyGroceriesDbContext _db;
        private readonly ILogger<ProductRepository> _logger;

        public ProductRepository(EasyGroceriesDbContext db, ILogger<ProductRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<Product>> GetAllAsync()
        {
           _logger.LogDebug("Fetching all products...");
            return await _db.Products.AsNoTracking().ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
           _logger.LogDebug("Fetching product with ID {ProductId}", id);
            return await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
