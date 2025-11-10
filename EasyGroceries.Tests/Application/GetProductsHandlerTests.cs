using AutoMapper;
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

namespace EasyGroceries.Tests.Handlers.Products
{
    public class GetProductsHandlerTests : IClassFixture<ApplicationFixture>
    {
        private readonly Mock<IProductRepository> _productRepoMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<ILogger<GetProductsHandler>> _loggerMock;
        private readonly GetProductsHandler _handler;

        public GetProductsHandlerTests(ApplicationFixture fixture)
        {
            _productRepoMock = fixture.ProductRepoMock;
            _mapperMock = new Mock<IMapper>();
            _loggerMock = new Mock<ILogger<GetProductsHandler>>();

            //  Pass all required dependencies to constructor
            _handler = new GetProductsHandler(
                _productRepoMock.Object,
                _mapperMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ReturnsPaginatedProducts_WhenProductsExist()
        {
            // Arrange
            var products = new System.Collections.Generic.List<Product>
            {
                new Product { Id = 1, Name = "Apple", Description = "Fresh", Price = 50, IsPhysical = true },
                new Product { Id = 2, Name = "Banana", Description = "Yellow", Price = 20, IsPhysical = true }
            };

            _productRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(products);

            _mapperMock.Setup(m => m.Map<System.Collections.Generic.List<EasyGroceries.Application.DTOs.ProductDto>>(products))
                       .Returns(new System.Collections.Generic.List<EasyGroceries.Application.DTOs.ProductDto>
                       {
                           new(1, "Apple", "Fresh", 50, true),
                           new(2, "Banana", "Yellow", 20, true)
                       });

            var query = new GetProductsQuery(PageNumber: 1, PageSize: 2);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Data.Count);
            _loggerMock.Verify(l =>
                l.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    null,
                    It.IsAny<Func<It.IsAnyType, System.Exception, string>>()),
                Times.AtLeastOnce);
        }

        [Fact]
        public async Task Handle_ReturnsEmptyList_WhenNoProductsExist()
        {
            // Arrange
            _productRepoMock.Setup(r => r.GetAllAsync())
                            .ReturnsAsync(new System.Collections.Generic.List<Product>());

            var query = new GetProductsQuery(PageNumber: 1, PageSize: 5);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Empty(result.Data);
            Assert.Equal(0, result.Pagination.TotalCount);
        }
    }
}
