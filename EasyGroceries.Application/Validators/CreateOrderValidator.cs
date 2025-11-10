using FluentValidation;
using EasyGroceries.Application.DTOs;

namespace EasyGroceries.Application.Validators;

public class CreateOrderValidator : AbstractValidator<OrderCreateDto>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0);
        RuleFor(x => x.Lines).NotNull().Must(x => x.Count > 0).WithMessage("At least one line is required");
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.ProductId).GreaterThan(0);
            line.RuleFor(l => l.Quantity).GreaterThan(0);
        });
        RuleFor(x => x.Recipient).NotEmpty();
        RuleFor(x => x.AddressLine).NotEmpty();
        RuleFor(x => x.City).NotEmpty();
        RuleFor(x => x.Postcode).NotEmpty();
        RuleFor(x => x.Phone).NotEmpty();
    }
}
