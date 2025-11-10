using AutoMapper;
using EasyGroceries.Application.Features.Orders;
using EasyGroceries.Application.Interfaces;
using EasyGroceries.Tests.Fixtures;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EasyGroceries.Tests.Handlers.Orders
{
    public class GetOrdersHandlerTests : IClassFixture<ApplicationFixture>
    {
        private readonly Mock<IOrderRepository> _orderRepoMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<ILogger<GetOrdersHandler>> _loggerMock;
        private readonly GetOrdersHandler _handler;

        public GetOrdersHandlerTests(ApplicationFixture fixture)
        {
            _orderRepoMock = fixture.OrderRepoMock;
            _mapperMock = new Mock<IMapper>();
            _loggerMock = new Mock<ILogger<GetOrdersHandler>>();

            //  Pass all dependencies required by constructor
            _handler = new GetOrdersHandler(
                _orderRepoMock.Object,
                _mapperMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnPaginatedOrders_WhenOrdersExist()
        {
            // Arrange
            var query = new GetOrdersQuery(PageNumber: 1, PageSize: 5);

            // You can add setup mocks for your repository
            _orderRepoMock.Setup(r => r.GetAllAsync())
                .ReturnsAsync(new System.Collections.Generic.List<EasyGroceries.Domain.Entities.Order>());

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            _loggerMock.Verify(
                l => l.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.AtLeastOnce);
        }
    }
}
