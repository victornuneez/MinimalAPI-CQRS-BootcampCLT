using MediatR;
using MinimalAPI.Application.Products.Dtos;

namespace MinimalAPI.Application.Products.Queries.GetProductById
{
    public record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;

}
