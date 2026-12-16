
namespace MinimalAPI.Domain.Abstractions
{
    // Contrato que debe cumplir la base de datos especifica implementada en Infraestructure.
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id, CancellationToken ct);

        void Add(Product product);

        Task<bool> ExistsByNameAsync(string name, int? excludeId, CancellationToken ct);

        //void Remove(Product product);

        Task SaveChangesAsync(CancellationToken ct);

    }
}
