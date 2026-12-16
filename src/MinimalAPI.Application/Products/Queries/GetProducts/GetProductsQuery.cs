using MediatR;
using MinimalAPI.Application.Products.Dtos;

namespace MinimalAPI.Application.Products.Queries.GetProducts
{
    public record GetProductsQuery(string? Search) : IRequest<IReadOnlyList<ProductDto>>;
}
