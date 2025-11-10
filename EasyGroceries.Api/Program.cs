using EasyGroceries.Api.Filters;
using EasyGroceries.Api.Middlewares;
using EasyGroceries.Application.Behaviors;
using EasyGroceries.Application.DTOs;
using EasyGroceries.Application.Features.Products;
using EasyGroceries.Application.Interfaces;
using EasyGroceries.Infrastructure.Data;
using EasyGroceries.Infrastructure.Repositories;
using EasyGroceries.Infrastructure.Seed;
using EasyGroceries.Infrastructure.UnitOfWork;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// AutoMapper
builder.Services.AddAutoMapper(typeof(EasyGroceries.Application.Mapping.DomainMappingProfile).Assembly);


// DbContext - SQLite
builder.Services.AddDbContext<EasyGroceriesDbContext>(options =>
    options.UseSqlite("Data Source=easygroceries.db"));

// MediatR
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(GetProductsHandler).Assembly);
});


// FluentValidation registration - scan assembly
builder.Services.AddValidatorsFromAssemblyContaining<OrderCreateDto>();

// MediatR pipeline
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// Controllers and JSON
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

// Application / Infrastructure DI
builder.Services.AddScoped<EasyGroceries.Application.Interfaces.IUnitOfWork, EasyGroceries.Infrastructure.UnitOfWork.UnitOfWork>();
builder.Services.AddScoped<EasyGroceries.Application.Interfaces.IProductRepository, EasyGroceries.Infrastructure.Repositories.ProductRepository>();
builder.Services.AddScoped<EasyGroceries.Application.Interfaces.IOrderRepository, EasyGroceries.Infrastructure.Repositories.OrderRepository>();

var app = builder.Build();

// Use correlation id middleware for structured logging
app.UseMiddleware<CorrelationIdMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Global exception middleware registration (demonstration)
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
await app.RunAsync();

// Minimal classes for middleware and filters included here to keep scaffold compact
namespace EasyGroceries.Api.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next; _logger = logger;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (FluentValidation.ValidationException vex)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsJsonAsync(new { Message = "Validation failed", Errors = vex.Errors.Select(e => e.ErrorMessage) });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await httpContext.Response.WriteAsJsonAsync(new { Message = "An unexpected error occurred" });
            }
        }
    }
}

namespace EasyGroceries.Api.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;
        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger) => _logger = logger;
        public void OnException(ExceptionContext context)
        {
            _logger.LogError(context.Exception, "Exception in MVC pipeline");
            context.Result = new ObjectResult(new { Message = "A server error occurred" }) { StatusCode = 500 };
        }
    }
}
