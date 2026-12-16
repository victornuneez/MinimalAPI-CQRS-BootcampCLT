
using MediatR;
using MinimalAPI.Application.Products.Dtos;
using MinimalAPI.Domain.Abstractions;

namespace MinimalAPI.Application.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto?>
    {
        private readonly IProductRepository _repository;


        public UpdateProductCommandHandler(IProductRepository repository)
        {
            _repository = repository;
        }


        public async Task<ProductDto?> Handle(UpdateProductCommand command, CancellationToken ct)
        {
            var product = await _repository.GetByIdAsync(command.Id, ct);
            if(product == null)
            {
                return null;
            }

            if(!string.IsNullOrWhiteSpace(command.Name) && await _repository.ExistsByNameAsync(command.Name, product.Id, ct))
            {
                throw new ArgumentException("Ya existe un producto con ese nombre");
            }

            product.Update(command.Name, command.Description, command.Price, command.Stock);
            await _repository.SaveChangesAsync(ct);

            return new ProductDto(product.Id, product.Name, product.Description, product.Price, product.Stock, product.CreatedAt, product.UpdatedAt);
        }
    }
}
