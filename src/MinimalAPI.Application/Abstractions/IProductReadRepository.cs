using MinimalAPI.Application.Products.Dtos;

namespace MinimalAPI.Application.Abstractions
{
    public interface IProductReadRepository
    {
        Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct);
    }
}
