using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

public class ScrapOrderRepository : IScrapOrderRepository
{
    private readonly InventoryDbContext _context;

    public ScrapOrderRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ScrapOrder>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ScrapOrders
            .Include(s => s.ScrapOrderItems)
            .OrderBy(s => s.Id)
            .ToListAsync(cancellationToken);
    }
}
