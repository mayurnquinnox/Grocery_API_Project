using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using EasyGroceries.Application.DTOs;
using EasyGroceries.Application.Interfaces;

namespace EasyGroceries.Application.Features.Products
{
    public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
    {
        private readonly IProductRepository _products;
        private readonly IMapper _mapper;
        private readonly ILogger<GetProductByIdHandler> _logger;

        public GetProductByIdHandler(
            IProductRepository products,
            IMapper mapper,
            ILogger<GetProductByIdHandler> logger)
        {
            _products = products ?? throw new ArgumentNullException(nameof(products));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
               _logger.LogDebug("Fetching product with Id={ProductId}", request.Id);

                var p = await _products.GetByIdAsync(request.Id);
                if (p == null)
                {
                    _logger.LogWarning("Product with Id={ProductId} not found", request.Id);
                    return null;
                }

                var dto = new ProductDto(p.Id, p.Name, p.Description, p.Price, p.IsPhysical);
                _logger.LogDebug("Successfully fetched product Id={ProductId}", request.Id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Handler failed while fetching product Id={ProductId}", request.Id);
                throw;
            }
        }
    }
}
