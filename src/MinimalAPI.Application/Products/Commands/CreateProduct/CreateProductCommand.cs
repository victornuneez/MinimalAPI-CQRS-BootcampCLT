using MediatR;
using MinimalAPI.Application.Products.Dtos;

namespace MinimalAPI.Application.Products.Commands.CreateProduct
{

    // Definimos el objeto que va a representar la solicitud de creacion de un producto.
    public record CreateProductCommand(
        string Name,
        string? Description,
        decimal Price,
        int Stock

        // Es una interfaz que actua como un permiso para que un objeto de datos pueda enviarse a traves de MediatR y llegar a su handler correspondiente.
        // En este caso indica que se va a devolver un ProductDto al cliente.
        ) : IRequest<ProductDto>;
}
