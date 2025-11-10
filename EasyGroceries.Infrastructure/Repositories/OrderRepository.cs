using EasyGroceries.Application.Interfaces;
using EasyGroceries.Domain.Entities;
using EasyGroceries.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyGroceries.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly EasyGroceriesDbContext _db;
        private readonly ILogger<OrderRepository> _logger;

        public OrderRepository(EasyGroceriesDbContext db, ILogger<OrderRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task AddAsync(Order order)
        {
           _logger.LogDebug("Adding order for customer {CustomerId}", order.CustomerId);
            await _db.Orders.AddAsync(order);
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
           _logger.LogDebug("Fetching order with ID {OrderId}", id);
            return await _db.Orders
                .Include(o => o.Lines)
                .Include(o => o.ShippingInfo)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Order>> GetAllAsync()
        {
           _logger.LogDebug("Fetching all orders...");
            return await _db.Orders.AsNoTracking()
                .Include(o => o.Lines)
                .ToListAsync();
        }
    }
}
