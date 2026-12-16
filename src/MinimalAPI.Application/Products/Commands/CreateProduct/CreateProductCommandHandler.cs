using MediatR;
using MinimalAPI.Domain;
using MinimalAPI.Domain.Abstractions;
using MinimalAPI.Application.Products.Dtos;

namespace MinimalAPI.Application.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler 
        // IRequestHandler es una interfaz proporcionada por MediatR que establece que solicitud procesar y que tipo de resultado devolver.
        : IRequestHandler<CreateProductCommand, ProductDto>
    {
        private readonly IProductRepository _repository;


        public CreateProductCommandHandler(IProductRepository repository)
        {
            // El sistema de DI de .NET crea por detras un objeto real de ProductRepository y guardamos su referencia en _repository.
            _repository = repository;
        }


        // Metodo que ejecuta MediatR cuando reciba el Command(CreateProductCommand).
        public async Task<ProductDto> Handle(CreateProductCommand command, CancellationToken ct)
        {
            var product = new Product(command.Name, command.Description, command.Price, command.Stock);

            if(await _repository.ExistsByNameAsync(product.Name, null, ct))
            {
                throw new ArgumentException("Ya existe un producto con ese nombre");
            }

            _repository.Add(product);

            await _repository.SaveChangesAsync(ct);

        // product contiene el Id porque EF Core mantiene una referencia en memoria al mismo objeto y lo actualiza automaticamente con el valor generado al guardar en la DB.
            return new ProductDto(product.Id, product.Name, product.Description, product.Price, product.Stock, product.CreatedAt, product.UpdatedAt);
        }
    }
}
