
using MediatR;
using MinimalAPI.Application.Abstractions;
using MinimalAPI.Application.Products.Dtos;

namespace MinimalAPI.Application.Products.Queries.GetProducts
{
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, IReadOnlyList<ProductDto>>
    {
        private readonly IProductReadRepository _repository;


        public GetProductsQueryHandler(IProductReadRepository repository)
        {
            _repository = repository;
        }


        public async Task<IReadOnlyList<ProductDto>> Handle(GetProductsQuery request, CancellationToken ct)
        {
            return await _repository.GetAllAsync(request.Search, ct);
        }
    }
}
