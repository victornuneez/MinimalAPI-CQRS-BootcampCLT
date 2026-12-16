using MinimalAPI.Application.Products.Dtos;

namespace MinimalAPI.Application.Abstractions
{
    public interface IProductReadRepository
    {
        Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct);

        Task<IReadOnlyList<ProductDto>> GetAllAsync(string? search, CancellationToken ct);
    }
}
