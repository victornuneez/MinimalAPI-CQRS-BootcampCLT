
using MediatR;

namespace MinimalAPI.Application.Products.Commands.DeleteProduct
{
    public record DeleteProductCommand(int Id) : IRequest<bool>; 
}
