
using MediatR;
using MinimalAPI.Application.Products.Dtos;

namespace MinimalAPI.Application.Products.Commands.PatchProduct
{
    public record PatchProductCommand(int Id, string? Name, string? Description, decimal? Price, int? Stock) : IRequest<ProductDto?>;
}
