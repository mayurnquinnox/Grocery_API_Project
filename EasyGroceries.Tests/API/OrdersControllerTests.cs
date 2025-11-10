using Xunit;
using Moq;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using EasyGroceries.Api.Controllers;
using EasyGroceries.Application.Features.Orders;
using EasyGroceries.Application.DTOs;
using System.Collections.Generic;
using EasyGroceries.Tests.Fixtures;

namespace EasyGroceries.Tests.Api
{
    /// <summary>
    /// Tests for OrdersController using shared ApiFixture.
    /// Ensures consistent setup for IMediator mocking.
    /// </summary>
    public class OrdersControllerTests : IClassFixture<ApiFixture>
    {
        private readonly ApiFixture _fixture;

        public OrdersControllerTests(ApiFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task Get_Returns_Ok_With_Pagination()
        {
            // Arrange
            var mediatorMock = _fixture.MediatorMock;
            var orders = new List<OrderDto>
            {
                new OrderDto(1, 0, System.DateTime.UtcNow, 100m, false, null, new List<OrderLineDto>())
            };

            var pagination = new PaginationResponse<OrderDto>(
                orders,
                new PaginationMetadata(1, 10, 1, 1, false, false)
            );

            mediatorMock
                .Setup(m => m.Send(It.IsAny<GetOrdersQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagination);

            var controller = new OrdersController(mediatorMock.Object);

            // Act
            var result = await controller.Get();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(pagination, ok.Value);
        }

        [Fact]
        public async Task GetById_Returns_NotFound_When_Null()
        {
            // Arrange
            var mediatorMock = _fixture.MediatorMock;
            mediatorMock
                .Setup(m => m.Send(It.IsAny<GetOrderByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((OrderDto?)null);

            var controller = new OrdersController(mediatorMock.Object);

            // Act
            var result = await controller.GetById(1);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetById_Returns_Ok_When_Found()
        {
            // Arrange
            var mediatorMock = _fixture.MediatorMock;
            var dto = new OrderDto(1, 0, System.DateTime.UtcNow, 50m, false, null, new List<OrderLineDto>());

            mediatorMock
                .Setup(m => m.Send(It.IsAny<GetOrderByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(dto);

            var controller = new OrdersController(mediatorMock.Object);

            // Act
            var result = await controller.GetById(1);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(dto, ok.Value);
        }
    }
}
