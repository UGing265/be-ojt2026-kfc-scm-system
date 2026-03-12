using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

public class UomRepository : IUomRepository
{
    private readonly InventoryDbContext _context;

    public UomRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Uom>> GetAllAsync()
    {
        return await _context.Uoms.ToListAsync();
    }

    public async Task<Uom?> GetByIdAsync(int id)
    {
        return await _context.Uoms.FirstOrDefaultAsync(u => u.Id == id);
    }


}
