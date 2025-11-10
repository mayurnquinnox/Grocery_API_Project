using Moq;
using EasyGroceries.Application.Interfaces;

namespace EasyGroceries.Tests.Fixtures
{
    /// <summary>
    /// Shared fixture for Application layer tests.
    /// Holds reusable repository mocks.
    /// </summary>
    public class ApplicationFixture
    {
        public Mock<IOrderRepository> OrderRepoMock { get; }
        public Mock<IProductRepository> ProductRepoMock { get; }

        public ApplicationFixture()
        {
            OrderRepoMock = new Mock<IOrderRepository>();
            ProductRepoMock = new Mock<IProductRepository>();
        }
    }
}
