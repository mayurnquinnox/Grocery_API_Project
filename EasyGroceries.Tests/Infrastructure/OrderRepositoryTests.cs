using System.Collections.Generic;
using System.Threading.Tasks;
using EasyGroceries.Domain.Entities;
using EasyGroceries.Infrastructure.Repositories;
using EasyGroceries.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EasyGroceries.Tests.Infrastructure
{
    /// <summary>
    /// Tests for OrderRepository using shared InfrastructureFixture.
    /// Ensures consistent in-memory EF Core setup across tests.
    /// </summary>
    public class OrderRepositoryTests : IClassFixture<InfrastructureFixture>
    {
        private readonly InfrastructureFixture _fixture;
        private readonly Mock<ILogger<OrderRepository>> _loggerMock;

        public OrderRepositoryTests(InfrastructureFixture fixture)
        {
            _fixture = fixture;
            _loggerMock = new Mock<ILogger<OrderRepository>>();
        }

        [Fact]
        public async Task AddAsync_Should_Add_Order_To_DbSet()
        {
            // Arrange
            var db = _fixture.DbContext;
            var repo = new OrderRepository(db, _loggerMock.Object);

            var order = new Order
            {
                CustomerId = 1,
                Total = 50,
                HasLoyaltyMembership = false,
                ShippingInfo = new ShippingInfo
                {
                    Recipient = "Test User",
                    AddressLine = "MG Road",
                    City = "Pune",
                    Postcode = "411001",
                    Phone = "9999999999"
                },
                Lines = new List<OrderLine>
                {
                    new OrderLine
                    {
                        ProductId = 1,
                        ProductName = "Apple",
                        Quantity = 2,
                        UnitPrice = 25,
                        LineTotal = 50,
                        IsPhysical = true
                    }
                }
            };

            // Act
            await repo.AddAsync(order);
            await db.SaveChangesAsync();

            // Assert
            var saved = await db.Orders.Include(o => o.Lines).FirstOrDefaultAsync(o => o.Id == order.Id);
            Assert.NotNull(saved);
            Assert.Equal(50, saved!.Total);
            Assert.Single(saved.Lines);
            Assert.Equal("Apple", saved.Lines[0].ProductName);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Order_When_Found()
        {
            // Arrange
            var db = _fixture.DbContext;
            var repo = new OrderRepository(db, _loggerMock.Object);

            var order = new Order
            {
                CustomerId = 2,
                Total = 200,
                HasLoyaltyMembership = true,
                ShippingInfo = new ShippingInfo
                {
                    Recipient = "Customer X",
                    AddressLine = "Station Road",
                    City = "Mumbai",
                    Postcode = "400001",
                    Phone = "8888888888"
                },
                Lines = new List<OrderLine>
                {
                    new OrderLine
                    {
                        ProductId = 2,
                        ProductName = "Banana",
                        Quantity = 4,
                        UnitPrice = 50,
                        LineTotal = 200,
                        IsPhysical = true
                    }
                }
            };

            await db.Orders.AddAsync(order);
            await db.SaveChangesAsync();

            // Act
            var result = await repo.GetByIdAsync(order.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(order.Total, result!.Total);
            Assert.Equal("Mumbai", result.ShippingInfo?.City);
            Assert.Single(result.Lines);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Null_When_Not_Found()
        {
            // Arrange
            var db = _fixture.DbContext;
            var repo = new OrderRepository(db, _loggerMock.Object);

            // Act
            var result = await repo.GetByIdAsync(999); // Non-existent ID

            // Assert
            Assert.Null(result);
        }
    }
}
