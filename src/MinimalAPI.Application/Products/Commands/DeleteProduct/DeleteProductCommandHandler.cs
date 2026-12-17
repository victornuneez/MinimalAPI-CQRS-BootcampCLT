
using MediatR;
using MinimalAPI.Domain.Abstractions;

namespace MinimalAPI.Application.Products.Commands.DeleteProduct
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IProductRepository _repository;



        public DeleteProductCommandHandler(IProductRepository repository)
        {
            _repository = repository;
        }


        public async Task<bool> Handle(DeleteProductCommand command, CancellationToken ct)
        {
            var product = await _repository.GetByIdAsync(command.Id, ct);
            if (product == null)
            {
                return false;
            }

            _repository.Remove(product);

            await _repository.SaveChangesAsync(ct);
            return true;

        }
    }
}
