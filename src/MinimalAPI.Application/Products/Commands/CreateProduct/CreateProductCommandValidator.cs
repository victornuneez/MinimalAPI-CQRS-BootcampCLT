using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MinimalAPI.Application.Products.Commands.CreateProduct
{
    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {

        public CreateProductCommandValidator(ProductSettings settings)
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("La descripción no puede superar los 500 caracteres");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("El precio debe ser mayor a cero")
                .PrecisionScale(18, 2, true).WithMessage("El precio tiene una precisión inválida");

            RuleFor(x => x.Stock)
                .GreaterThanOrEqualTo(settings.MinimumStock)
                .WithMessage($"El stock mínimo permitido es {settings.MinimumStock}.");
        }
    }
}
