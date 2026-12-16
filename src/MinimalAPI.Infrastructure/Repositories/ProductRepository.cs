using MinimalAPI.Domain;
using MinimalAPI.Domain.Abstractions;
using MinimalAPI.Infrastructure.Persistence;

namespace MinimalAPI.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;



        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public void Add(Product product)
        {
            _context.Products.Add(product);
        }


        public async Task SaveChangesAsync(CancellationToken ct)
        {
            await _context.SaveChangesAsync(ct);
        }
    }
}
