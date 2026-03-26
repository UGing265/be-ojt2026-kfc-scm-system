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
            .Include(p => p.Category)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetAllActiveAsync()
    {
        return await _context.Products
            .Include(p => p.BaseUom)
            .Include(p => p.PurchaseUom)
            .Include(p => p.Category)
            .Where(p => p.IsActive == true)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetAllArchivedAsync()
    {
        return await _context.Products
            .Include(p => p.BaseUom)
            .Include(p => p.PurchaseUom)
            .Include(p => p.Category)
            .Where(p => p.IsActive == false)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetByLocationIdAsync(int locationId)
    {
        var productIds = await _context.CurrentInventories
            .Where(ci => ci.LocationId == locationId && ci.ProductId != null)
            .Select(ci => ci.ProductId.Value)
            .Distinct()
            .ToListAsync();

        if (productIds.Count == 0)
        {
            return new List<Product>();
        }

        return await _context.Products
            .Include(p => p.BaseUom)
            .Include(p => p.PurchaseUom)
            .Include(p => p.Category)
            .Where(p => productIds.Contains(p.Id) && p.IsActive == true)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.BaseUom)
            .Include(p => p.PurchaseUom)
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product?> GetByCodeAsync(string code)
    {
        return await _context.Products
            .Include(p => p.BaseUom)
            .Include(p => p.PurchaseUom)
            .Include(p => p.Category)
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

    public async Task<int> GetNextSequenceAsync(string productType, string categoryCode)
    {
        var prefix = $"KFC-{productType}-{categoryCode}-";
        var count = await _context.Products
            .CountAsync(p => p.Code.StartsWith(prefix));
        return count + 1;
    }
    public async Task<List<string>> GetDistinctProductTypesAsync()
    {
        return await _context.Products
                    .Where(p => p.IsActive == true && !string.IsNullOrWhiteSpace(p.ProductType))
                    .Select(p => p.ProductType!)
                    .Distinct()
                    .ToListAsync();
    }
}
