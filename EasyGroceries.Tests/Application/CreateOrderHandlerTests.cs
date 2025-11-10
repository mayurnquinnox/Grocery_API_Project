using AutoMapper;
using EasyGroceries.Application.DTOs;
using EasyGroceries.Application.Interfaces;
using EasyGroceries.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EasyGroceries.Application.Features.Orders
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, int>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateOrderHandler> _logger;

        public CreateOrderHandler(IUnitOfWork uow, IMapper mapper, ILogger<CreateOrderHandler> logger)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (request.Order == null)
                throw new ArgumentNullException(nameof(request.Order), "Order cannot be null");

            if (_uow.Products == null || _uow.Orders == null)
                throw new InvalidOperationException("Repositories are not properly initialized in UnitOfWork.");

            try
            {
                var dto = request.Order;
                decimal total = 0m;

                var order = new Order
                {
                    CustomerId = dto.CustomerId,
                    CreatedAt = DateTime.UtcNow,
                    HasLoyaltyMembership = dto.BuyLoyaltyMembership,
                    ShippingInfo = new ShippingInfo
                    {
                        Recipient = dto.Recipient,
                        AddressLine = dto.AddressLine,
                        City = dto.City,
                        Postcode = dto.Postcode,
                        Phone = dto.Phone
                    }
                };

                //  Ensure product lookups are valid and calculated safely
                foreach (var line in dto.Lines)
                {
                    var product = await _uow.Products.GetByIdAsync(line.ProductId);
                    if (product == null)
                        throw new Exception($"Product with ID {line.ProductId} not found.");

                    decimal lineTotal = product.Price * line.Quantity;

                    if (dto.BuyLoyaltyMembership)
                        lineTotal *= 0.8m; // 20% discount

                    total += lineTotal;

                    order.Lines.Add(new OrderLine
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Quantity = line.Quantity,
                        UnitPrice = product.Price,
                        LineTotal = lineTotal,
                        IsPhysical = product.IsPhysical
                    });
                }

                //  Add membership cost if applicable
                if (dto.BuyLoyaltyMembership)
                    total += 5m; // membership fee

                order.Total = total;

                //  Save and return ID
                await _uow.Orders.AddAsync(order);
                await _uow.SaveChangesAsync();

               _logger.LogDebug("Order created successfully with ID: {OrderId}, Total: {Total}", order.Id, order.Total);

                return order.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order.");
                throw;
            }
        }
    }
}
