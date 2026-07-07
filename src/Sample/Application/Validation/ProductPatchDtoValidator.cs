using CrudMinimalApiSample.Application.DTOs;
using FluentValidation;

namespace CrudMinimalApiSample.Application.Validation;

public class ProductPatchDtoValidator : AbstractValidator<ProductPatchDto>
{
    public ProductPatchDtoValidator()
    {
        RuleFor(x => x.Name).MaximumLength(200).When(x => x.Name is not null);

        RuleFor(x => x.Price).GreaterThanOrEqualTo(0).When(x => x.Price.HasValue);
    }
}