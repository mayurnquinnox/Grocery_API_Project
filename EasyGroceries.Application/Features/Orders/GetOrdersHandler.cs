using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using EasyGroceries.Application.DTOs;
using EasyGroceries.Application.Interfaces;

namespace EasyGroceries.Application.Features.Orders
{
    public class GetOrdersHandler : IRequestHandler<GetOrdersQuery, PaginationResponse<OrderDto>>
    {
        private readonly IOrderRepository _orders;
        private readonly IMapper _mapper;
        private readonly ILogger<GetOrdersHandler> _logger;

        public GetOrdersHandler(IOrderRepository orders, IMapper mapper, ILogger<GetOrdersHandler> logger)
        {
            _orders = orders ?? throw new ArgumentNullException(nameof(orders));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<PaginationResponse<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
        {
            try
            {
               _logger.LogDebug("Fetching orders for Page={Page}, Size={Size}", request.PageNumber, request.PageSize);

                // Example paging logic if your repository returns all orders
                var dtos = (await _orders.GetAllAsync())
                    .Select(order => _mapper.Map<OrderDto>(order))
                    .ToList();

                var totalCount = dtos.Count;
                var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);
                var paged = dtos.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize).ToList();

                var meta = new PaginationMetadata(request.PageNumber, request.PageSize, totalCount, totalPages);
                return new PaginationResponse<OrderDto>(paged, meta);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Handler failed while fetching orders");
                throw;
            }
        }
    }
}
