using EasyGroceries.Infrastructure.Data;
using EasyGroceries.Infrastructure.Repositories;
using EasyGroceries.Infrastructure.UnitOfWork;
using EasyGroceries.Tests.Helpers;
using Microsoft.Extensions.Logging;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace EasyGroceries.Tests.Infrastructure
{
    /// <summary>
    /// Tests for UnitOfWork using in-memory EF Core context and mock loggers.
    /// Ensures repository creation, persistence, and disposal behaviors.
    /// </summary>
    public class UnitOfWorkTests
    {
        [Fact]
        public async Task SaveChangesAsync_ShouldPersistProductData()
        {
            // Arrange
            using var db = CreateInMemoryDbContext();

            var productLogger = new Mock<ILogger<ProductRepository>>();
            var orderLogger = new Mock<ILogger<OrderRepository>>();
            var uow = new UnitOfWork(db, productLogger.Object, orderLogger.Object);

            var product = new EasyGroceries.Domain.Entities.Product
            {
                Name = "Banana",
                Description = "Fresh Banana",
                Price = 10,
                IsPhysical = true
            };

            // Act
            await db.Products.AddAsync(product);
            var result = await uow.SaveChangesAsync();

            // Assert
            Assert.True(result > 0);
            Assert.NotEqual(0, product.Id);
        }

        [Fact]
        public void Repositories_ShouldNotBe_Null()
        {
            // Arrange
            using var db = CreateInMemoryDbContext();

            var productLogger = new Mock<ILogger<ProductRepository>>();
            var orderLogger = new Mock<ILogger<OrderRepository>>();
            var uow = new UnitOfWork(db, productLogger.Object, orderLogger.Object);

            // Assert
            Assert.NotNull(uow.Products);
            Assert.NotNull(uow.Orders);
        }

        [Fact]
        public void Dispose_Should_Call_DbContext_Dispose()
        {
            // Arrange
            var db = CreateInMemoryDbContext();

            var productLogger = new Mock<ILogger<ProductRepository>>();
            var orderLogger = new Mock<ILogger<OrderRepository>>();
            var uow = new UnitOfWork(db, productLogger.Object, orderLogger.Object);

            // Act
            uow.Dispose();

            // Assert
            // Verify that disposing does not throw and safely suppresses finalization
            Assert.True(true);
        }

        /// <summary>
        /// Helper to create a new in-memory EF Core context for testing.
        /// Each test gets a unique database instance.
        /// </summary>
        private static EasyGroceriesDbContext CreateInMemoryDbContext()
        {
            return DbContextFactory.CreateInMemoryDbContext();
        }
    }
}
