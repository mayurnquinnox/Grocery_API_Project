using Moq;
using MediatR;

namespace EasyGroceries.Tests.Fixtures
{
    public class ApiFixture
    {
        public Mock<IMediator> MediatorMock { get; }

        public ApiFixture()
        {
            MediatorMock = new Mock<IMediator>();
        }

        public void Reset()
        {
            MediatorMock.Reset();
        }
    }
}
