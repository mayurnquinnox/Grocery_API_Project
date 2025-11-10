using Xunit;
using Moq;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using EasyGroceries.Api.Controllers;
using EasyGroceries.Application.DTOs;
using EasyGroceries.Application.Features.Products;
using EasyGroceries.Tests.Fixtures;
using System.Collections.Generic;

namespace EasyGroceries.Tests.Api
{
    public class ProductsControllerTests : IClassFixture<ApiFixture>
    {
        private readonly ApiFixture _fixture;

        public ProductsControllerTests(ApiFixture fixture)
        {
            _fixture = fixture;
            _fixture.MediatorMock.Reset(); // ensures clean mock per test
        }

        [Fact]
        public async Task Get_Returns_Ok_With_PaginationResponse()
        {
            // Arrange
            var products = new List<ProductDto>
            {
                new ProductDto(1, "Apple", "Fresh", 10m, true)
            };

            var pagination = new PaginationResponse<ProductDto>(
                products,
                new PaginationMetadata(1, 10, 1, 1, false, false)
            );

            _fixture.MediatorMock
                .Setup(m => m.Send(It.IsAny<GetProductsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagination);

            var controller = new ProductsController(_fixture.MediatorMock.Object);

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
            _fixture.MediatorMock
                .Setup(m => m.Send(It.IsAny<GetProductByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ProductDto?)null);

            var controller = new ProductsController(_fixture.MediatorMock.Object);

            // Act
            var result = await controller.GetById(5);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetById_Returns_Ok_When_Found()
        {
            // Arrange
            var dto = new ProductDto(2, "Banana", "Yellow", 5m, true);

            _fixture.MediatorMock
                .Setup(m => m.Send(It.IsAny<GetProductByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(dto);

            var controller = new ProductsController(_fixture.MediatorMock.Object);

            // Act
            var result = await controller.GetById(2);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(dto, ok.Value);
        }
    }
}
