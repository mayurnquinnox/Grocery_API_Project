using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using EasyGroceries.Application.DTOs;
using EasyGroceries.Application.Interfaces;

namespace EasyGroceries.Application.Features.Products
{
    public class GetProductsHandler : IRequestHandler<GetProductsQuery, PaginationResponse<ProductDto>>
    {
        private readonly IProductRepository _products;
        private readonly IMapper _mapper;
        private readonly ILogger<GetProductsHandler> _logger;

        public GetProductsHandler(
            IProductRepository products,
            IMapper mapper,
            ILogger<GetProductsHandler> logger)
        {
            _products = products ?? throw new ArgumentNullException(nameof(products));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<PaginationResponse<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            try
            {
               _logger.LogDebug("Fetching products for Page={Page}, Size={Size}", request.PageNumber, request.PageSize);

                // Fetch all products and map to DTO
                var dtos = (await _products.GetAllAsync())
                    .Select(p => _mapper.Map<ProductDto>(p))
                    .ToList();

                var totalCount = dtos.Count;
                var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

                var paged = dtos
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                //  Pagination metadata fix
                var hasNextPage = request.PageNumber < totalPages;
                var hasPreviousPage = request.PageNumber > 1;

                var meta = new PaginationMetadata(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    totalPages,
                    hasNextPage,
                    hasPreviousPage
                );

                _logger.LogDebug("Retrieved {Count} products for Page={Page}", paged.Count, request.PageNumber);
                return new PaginationResponse<ProductDto>(paged, meta);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Handler failed while fetching products");
                throw;
            }
        }
    }
}
