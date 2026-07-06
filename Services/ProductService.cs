using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Data;
using ProductManagementAPI.Models;

namespace ProductManagementAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProductService> _logger;

        public ProductService(AppDbContext context, ILogger<ProductService> logger)
        {
            _context = context;
            _logger  = logger;
        }

        // ── Read ───────────────────────────────────────────────────────────────

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
            => await _context.Products.AsNoTracking().ToListAsync();

        public async Task<Product?> GetProductByIdAsync(int id)
            => await _context.Products.FindAsync(id);

        public async Task<IEnumerable<Product>> SearchByCategoryAsync(string category)
            => await _context.Products
                             .AsNoTracking()
                             .Where(p => p.Category.ToLower() == category.ToLower())
                             .ToListAsync();

        // ── Write ──────────────────────────────────────────────────────────────

        public async Task<Product> CreateProductAsync(Product product)
        {
            product.CreatedDate = DateTime.UtcNow;
            product.UpdatedDate = DateTime.UtcNow;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Product Created – Id: {Id} | Name: {Name} | Category: {Category} | Price: {Price}",
                product.Id, product.Name, product.Category, product.Price);

            return product;
        }

        public async Task<Product?> UpdateProductAsync(int id, Product product)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing is null) return null;

            existing.Name        = product.Name;
            existing.Category    = product.Category;
            existing.Price       = product.Price;
            existing.Stock       = product.Stock;
            existing.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Product Updated – Id: {Id} | Name: {Name} | Category: {Category} | Price: {Price}",
                existing.Id, existing.Name, existing.Category, existing.Price);

            return existing;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Product Deleted – Id: {Id} | Name: {Name}",
                product.Id, product.Name);

            return true;
        }
    }
}
