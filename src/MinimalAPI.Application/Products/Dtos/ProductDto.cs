
namespace MinimalAPI.Application.Products.Dtos

// Objeto que transporta los datos del Producto a devolver al cliente.
{
    public record ProductDto(
        int Id,
        string Name,
        string? Description,
        decimal Price,
        int Stock,
        DateTime CreatedAt,
        DateTime? UpdatedAt
        );
}
