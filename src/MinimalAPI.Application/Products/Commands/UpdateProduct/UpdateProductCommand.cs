
using MediatR;
using MinimalAPI.Application.Products.Dtos;

namespace MinimalAPI.Application.Products.Commands.UpdateProduct
{
    public record UpdateProductCommand(int Id, string Name, string? Description, decimal Price, int Stock) : IRequest<ProductDto?>;
}
