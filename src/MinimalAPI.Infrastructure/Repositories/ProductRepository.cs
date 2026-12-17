using Microsoft.EntityFrameworkCore;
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

        public async Task<Product?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId, CancellationToken ct)
        {
            return await _context.Products.AnyAsync(p =>
            p.Name.ToLower() == name.Trim().ToLower() && (excludeId == null || p.Id != excludeId), ct);
        }


        public async Task SaveChangesAsync(CancellationToken ct)
        {
            await _context.SaveChangesAsync(ct);
        }

        public void Remove(Product product)
        {
            _context.Products.Remove(product);
        }
    }
}
