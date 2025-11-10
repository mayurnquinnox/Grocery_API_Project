using AutoMapper;
using EasyGroceries.Application.DTOs;
using EasyGroceries.Application.Features.Products;
using EasyGroceries.Application.Interfaces;
using EasyGroceries.Domain.Entities;
using EasyGroceries.Tests.Fixtures;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EasyGroceries.Tests.Application.Handlers
{
    /// <summary>
    /// Tests for GetProductByIdHandler using shared ApplicationFixture.
    /// </summary>
    public class GetProductByIdHandlerTests : IClassFixture<ApplicationFixture>
    {
        private readonly Mock<IProductRepository> _productRepoMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<ILogger<GetProductByIdHandler>> _loggerMock;
        private readonly GetProductByIdHandler _handler;

        public GetProductByIdHandlerTests(ApplicationFixture fixture)
        {
            _productRepoMock = fixture.ProductRepoMock;
            _mapperMock = new Mock<IMapper>();
            _loggerMock = new Mock<ILogger<GetProductByIdHandler>>();

            //  Pass all dependencies expected by the handler
            _handler = new GetProductByIdHandler(
                _productRepoMock.Object,
                _mapperMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_Returns_Product_When_Found()
        {
            // Arrange
            var product = new Product
            {
                Id = 1,
                Name = "Apple",
                Description = "Fresh red apple",
                Price = 10m,
                IsPhysical = true
            };

            _productRepoMock.Setup(r => r.GetByIdAsync(1))
                            .ReturnsAsync(product);

            var productDto = new ProductDto(
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                product.IsPhysical);

            _mapperMock.Setup(m => m.Map<ProductDto>(product))
                       .Returns(productDto);

            var query = new GetProductByIdQuery(1);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(product.Id, result.Id);
            Assert.Equal(product.Name, result.Name);
            Assert.Equal(product.Price, result.Price);
            Assert.True(result.IsPhysical);
        }

        [Fact]
        public async Task Handle_Returns_Null_When_Product_Not_Found()
        {
            // Arrange
            _productRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                            .ReturnsAsync((Product?)null);

            var query = new GetProductByIdQuery(99);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Null(result);
            _loggerMock.Verify(
                l => l.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<System.Exception>(),
                    It.IsAny<Func<It.IsAnyType, System.Exception, string>>()),
                Times.Never);
        }
    }
}
