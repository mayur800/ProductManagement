using Microsoft.EntityFrameworkCore;
using ProductManagement.Data;
using ProductManagement.Models;

namespace ProductManagement.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task<Product> AddAsync(Product product)
        {
            // Calculate Sales Price (122.5% + 10% VAT)
            product.SalesPrice = Math.Round((product.CostPrice * 1.2250M) * 1.10M, 2);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> UpdateAsync(int id, Product product)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null) return null;

            existing.ProductName = product.ProductName;
            existing.CostPrice = product.CostPrice;
            existing.Qty = product.Qty;
            existing.SalesPrice = Math.Round((product.CostPrice * 1.2250M) * 1.10M, 2);

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var prod = await _context.Products.FindAsync(id);
            if (prod == null) return false;

            _context.Products.Remove(prod);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
