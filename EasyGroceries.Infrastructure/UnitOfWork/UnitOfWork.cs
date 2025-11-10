using EasyGroceries.Application.Interfaces;
using EasyGroceries.Infrastructure.Data;
using EasyGroceries.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace EasyGroceries.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly EasyGroceriesDbContext _db;
        private readonly ILogger<ProductRepository> _productLogger;
        private readonly ILogger<OrderRepository> _orderLogger;
        private bool _disposed = false;

        public UnitOfWork(
            EasyGroceriesDbContext db,
            ILogger<ProductRepository> productLogger,
            ILogger<OrderRepository> orderLogger)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _productLogger = productLogger ?? throw new ArgumentNullException(nameof(productLogger));
            _orderLogger = orderLogger ?? throw new ArgumentNullException(nameof(orderLogger));

            Products = new ProductRepository(_db, _productLogger);
            Orders = new OrderRepository(_db, _orderLogger);
        }

        public IProductRepository Products { get; }
        public IOrderRepository Orders { get; }

        public async Task<int> SaveChangesAsync() => await _db.SaveChangesAsync();

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                    _db.Dispose();

                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~UnitOfWork() => Dispose(false);
    }
}
