using EasyGroceries.Infrastructure.Data;
using EasyGroceries.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace EasyGroceries.Tests.Fixtures
{
    public class InfrastructureFixture : IDisposable
    {
        private bool _disposed;
        public EasyGroceriesDbContext DbContext { get; }

        public InfrastructureFixture()
        {
            var options = new DbContextOptionsBuilder<EasyGroceriesDbContext>()
                .UseInMemoryDatabase("TestDb_" + Guid.NewGuid())
                .Options;

            DbContext = new EasyGroceriesDbContext(options);

            // Seed initial data
            if (!DbContext.Products.Any())
            {
                DbContext.Products.AddRange(
                    new EasyGroceries.Domain.Entities.Product { Name = "Apple", Description = "Fresh Apple", Price = 5, IsPhysical = true },
                    new EasyGroceries.Domain.Entities.Product { Name = "Banana", Description = "Sweet Banana", Price = 3, IsPhysical = true }
                );
                DbContext.SaveChanges();
            }
        }

        //  Standard dispose pattern
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    DbContext.Dispose();
                }

                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
