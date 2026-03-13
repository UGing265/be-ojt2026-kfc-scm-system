using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly InventoryDbContext _context;

    public ProductRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.BaseUom)
            .Include(p => p.PurchaseUom)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetAllActiveAsync()
    {
        return await _context.Products
            .Include(p => p.BaseUom)
            .Include(p => p.PurchaseUom)
            .Where(p => p.IsActive == true)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetAllArchivedAsync()
    {
        return await _context.Products
            .Include(p => p.BaseUom)
            .Include(p => p.PurchaseUom)
            .Where(p => p.IsActive == false)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.BaseUom)
            .Include(p => p.PurchaseUom)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product?> GetByCodeAsync(string code)
    {
        return await _context.Products
            .Include(p => p.BaseUom)
            .Include(p => p.PurchaseUom)
            .FirstOrDefaultAsync(p => p.Code.ToLower() == code.ToLower());
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }


    
}
