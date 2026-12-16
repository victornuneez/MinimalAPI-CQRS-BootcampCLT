using Microsoft.EntityFrameworkCore;
using MinimalAPI.Application.Abstractions;
using MinimalAPI.Application.Products.Dtos;
using MinimalAPI.Infrastructure.Persistence;

namespace MinimalAPI.Infrastructure.Repositories
{
    public class ProductReadRepository : IProductReadRepository
    {
        private readonly ApplicationDbContext _context;


        public ProductReadRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct)
        {
            // El filtrado del producto se realiza en la DB, se obtiene y se devuelve solo el producto que coincida con el filtro.
            return await _context.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.Stock, p.CreatedAt, p.UpdatedAt))
                .FirstOrDefaultAsync(ct);
        }
    }
}
