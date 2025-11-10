using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using EasyGroceries.Application.DTOs;
using EasyGroceries.Application.Interfaces;

namespace EasyGroceries.Application.Features.Orders
{
    public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, OrderDto?>
    {
        private readonly IOrderRepository _orders;
        private readonly IMapper _mapper;
        private readonly ILogger<GetOrderByIdHandler> _logger;

        public GetOrderByIdHandler(
            IOrderRepository orders,
            IMapper mapper,
            ILogger<GetOrderByIdHandler> logger)
        {
            _orders = orders ?? throw new ArgumentNullException(nameof(orders));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
               _logger.LogDebug("Retrieving order {OrderId}", request.Id);

                var order = await _orders.GetByIdAsync(request.Id);
                if (order == null)
                {
                    _logger.LogWarning("Order {OrderId} not found", request.Id);
                    return null;
                }

                var dto = _mapper.Map<OrderDto>(order);
                _logger.LogDebug("Successfully mapped order {OrderId}", request.Id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Handler failed while retrieving order {OrderId}", request.Id);
                throw;
            }
        }
    }
}
