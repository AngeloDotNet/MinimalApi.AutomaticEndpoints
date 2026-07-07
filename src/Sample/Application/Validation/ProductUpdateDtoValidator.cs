using CrudMinimalApiSample.Application.DTOs;
using FluentValidation;

namespace CrudMinimalApiSample.Application.Validation;

public class ProductUpdateDtoValidator : AbstractValidator<ProductUpdateDto>
{
    public ProductUpdateDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);

        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);

        RuleFor(x => x.IsActive).NotNull();
    }
}