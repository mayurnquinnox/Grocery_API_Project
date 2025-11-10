using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using EasyGroceries.Application.Interfaces;
using EasyGroceries.Domain.Entities;

namespace EasyGroceries.Application.Features.Orders
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, int>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateOrderHandler> _logger;

        public CreateOrderHandler(
            IUnitOfWork uow,
            IMapper mapper,
            ILogger<CreateOrderHandler> logger)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogDebug("Handling CreateOrderCommand for CustomerId={CustomerId}", request.Order.CustomerId);

                var order = _mapper.Map<Order>(request.Order);
                if (order.CreatedAt == default)
                    order.CreatedAt = DateTime.UtcNow;

                // Fill product details before saving
                foreach (var line in order.Lines)
                {
                    var product = await _uow.Products.GetByIdAsync(line.ProductId);
                    if (product == null)
                        throw new Exception($"Product with ID {line.ProductId} not found.");

                    line.ProductName = product.Name;
                    line.UnitPrice = product.Price;
                    line.LineTotal = line.Quantity * product.Price;
                    line.IsPhysical = product.IsPhysical;
                }

                order.Total = order.Lines.Sum(l => l.LineTotal);

                await _uow.Orders.AddAsync(order);
                await _uow.SaveChangesAsync();

               _logger.LogDebug("Order created successfully with Id={OrderId}", order.Id);
                return order.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating order for CustomerId={CustomerId}", request.Order.CustomerId);
                throw;
            }
        }

    }
}
