
using MediatR;
using MinimalAPI.Application.Abstractions;
using MinimalAPI.Application.Products.Dtos;

namespace MinimalAPI.Application.Products.Queries.GetProductById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
    {
        private readonly IProductReadRepository _repository;


        public GetProductByIdQueryHandler(IProductReadRepository repository)
        {
            _repository = repository;
        }


        public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken ct)
        {
            return await _repository.GetByIdAsync(request.Id, ct);
        }
    }
}
