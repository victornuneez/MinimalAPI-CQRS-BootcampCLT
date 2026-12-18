using FluentValidation;

namespace MinimalAPI.Application.Products.Commands.PatchProduct;

public class PatchProductCommandValidator
    : AbstractValidator<PatchProductCommand>
{
    public PatchProductCommandValidator(ProductSettings settings)
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID debe ser mayor a cero");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre no puede estar vacío")
            .MaximumLength(100)
            .When(x => x.Name is not null);

        RuleFor(x => x.Description)
            .MaximumLength(500);

        RuleFor(x => x.Price!.Value)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a cero")
            .PrecisionScale(18, 2, true)
            .OverridePropertyName("Price")
            .When(x => x.Price.HasValue);

        RuleFor(x => x.Stock!.Value)
            .GreaterThanOrEqualTo(settings.MinimumStock)
            .WithMessage($"El stock mínimo permitido es {settings.MinimumStock}.")
            .OverridePropertyName("Stock")
            .When(x => x.Stock.HasValue);
    }
}