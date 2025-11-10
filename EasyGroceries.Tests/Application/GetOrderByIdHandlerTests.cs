using AutoMapper;
using EasyGroceries.Application.DTOs;
using EasyGroceries.Application.Features.Orders;
using EasyGroceries.Application.Interfaces;
using EasyGroceries.Domain.Entities;
using EasyGroceries.Tests.Fixtures;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EasyGroceries.Tests.Handlers.Orders
{
    public class GetOrderByIdHandlerTests : IClassFixture<ApplicationFixture>
    {
        private readonly Mock<IOrderRepository> _orderRepoMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<ILogger<GetOrderByIdHandler>> _loggerMock;
        private readonly GetOrderByIdHandler _handler;

        public GetOrderByIdHandlerTests(ApplicationFixture fixture)
        {
            _orderRepoMock = fixture.OrderRepoMock;
            _mapperMock = new Mock<IMapper>();
            _loggerMock = new Mock<ILogger<GetOrderByIdHandler>>();

            _handler = new GetOrderByIdHandler(_orderRepoMock.Object, _mapperMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ReturnsOrder_WhenOrderExists()
        {
            // Arrange
            var order = new Order
            {
                Id = 1,
                CustomerId = 101,
                CreatedAt = DateTime.UtcNow,
                Total = 200,
                HasLoyaltyMembership = true,
                ShippingInfo = new ShippingInfo
                {
                    Recipient = "John Doe",
                    AddressLine = "123 Main St",
                    City = "Pune",
                    Postcode = "411001",
                    Phone = "9876543210"
                },
                Lines = new List<OrderLine>
                {
                    new OrderLine
                    {
                        Id = 1,
                        ProductId = 10,
                        ProductName = "Apple",
                        Quantity = 2,
                        UnitPrice = 50,
                        LineTotal = 100,
                        IsPhysical = true
                    },
                    new OrderLine
                    {
                        Id = 2,
                        ProductId = 20,
                        ProductName = "Banana",
                        Quantity = 4,
                        UnitPrice = 25,
                        LineTotal = 100,
                        IsPhysical = true
                    }
                }
            };

            var expectedDto = new OrderDto(
                Id: order.Id,
                CustomerId: order.CustomerId,
                CreatedAt: order.CreatedAt,
                Total: order.Total,
                HasLoyaltyMembership: order.HasLoyaltyMembership,
                ShippingInfo: new ShippingInfoDto(
                    1,
                    order.ShippingInfo.AddressLine,
                    order.ShippingInfo.City,
                    order.ShippingInfo.Postcode,
                    order.ShippingInfo.Phone
                ),
               Lines: new List<OrderLineDto>
                {
                    new OrderLineDto(1, 10, 2),
                    new OrderLineDto(2, 20, 4)
                }
            );

            _orderRepoMock.Setup(r => r.GetByIdAsync(order.Id))
                          .ReturnsAsync(order);

            _mapperMock.Setup(m => m.Map<OrderDto>(order))
                       .Returns(expectedDto);

            // Act
            var result = await _handler.Handle(new GetOrderByIdQuery(order.Id), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedDto.Id, result.Id);
            Assert.Equal(expectedDto.CustomerId, result.CustomerId);
            Assert.Equal(expectedDto.Total, result.Total);
            Assert.Equal(expectedDto.Lines.Count, result.Lines.Count);
            Assert.Equal(expectedDto.ShippingInfo.City, result.ShippingInfo.City);

            // Verify logger
            _loggerMock.Verify(
                l => l.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.AtLeastOnce);
        }

        [Fact]
        public async Task Handle_ReturnsNull_WhenOrderDoesNotExist()
        {
            // Arrange
            _orderRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                          .ReturnsAsync((Order?)null);

            // Act
            var result = await _handler.Handle(new GetOrderByIdQuery(999), CancellationToken.None);

            // Assert
            Assert.Null(result);

            _loggerMock.Verify(
                l => l.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.AtLeastOnce);
        }
    }
}
