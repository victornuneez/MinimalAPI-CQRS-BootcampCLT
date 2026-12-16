using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MinimalAPI.Application.Products.Commands.CreateProduct
{
    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);

            RuleFor(x => x.Description).MaximumLength(500);

            RuleFor(x => x.Price).GreaterThan(0);

            RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
        }
    }
}
