

using MediatR;
using MinimalAPI.Application.Products.Dtos;
using MinimalAPI.Domain.Abstractions;

namespace MinimalAPI.Application.Products.Commands.PatchProduct
{
    public class PatchProductCommandHandler : IRequestHandler<PatchProductCommand, ProductDto?>
    {
        private readonly IProductRepository _repository;


        public PatchProductCommandHandler(IProductRepository repository)
        {
            _repository = repository;
        }


        public async Task<ProductDto?> Handle(PatchProductCommand command, CancellationToken ct)
        {
            var product = await _repository.GetByIdAsync(command.Id, ct);

            if (product == null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(command.Name) && await _repository.ExistsByNameAsync(command.Name, product.Id, ct))
            {
                throw new ArgumentException("Ya existe un producto con este nombre");
            }

            product.Update(command.Name ?? product.Name, command.Description ?? product.Description, command.Price ?? product.Price, command.Stock ?? product.Stock);

            await _repository.SaveChangesAsync(ct);

            return new ProductDto(product.Id, product.Name, product.Description, product.Price, product.Stock, product.CreatedAt, product.UpdatedAt);
        }
    }
}
