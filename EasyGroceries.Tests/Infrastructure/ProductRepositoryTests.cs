using EasyGroceries.Infrastructure.Data;
using EasyGroceries.Infrastructure.Repositories;
using EasyGroceries.Tests.Fixtures;
using Microsoft.Extensions.Logging;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace EasyGroceries.Tests.Infrastructure
{
    public class ProductRepositoryTests : IClassFixture<InfrastructureFixture>
    {
        private readonly InfrastructureFixture _fixture;
        private readonly ProductRepository _repository;
        private readonly Mock<ILogger<ProductRepository>> _loggerMock;

        public ProductRepositoryTests(InfrastructureFixture fixture)
        {
            _fixture = fixture;
            _loggerMock = new Mock<ILogger<ProductRepository>>();
            _repository = new ProductRepository(_fixture.DbContext, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnProducts()
        {
            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
        }
    }
}
