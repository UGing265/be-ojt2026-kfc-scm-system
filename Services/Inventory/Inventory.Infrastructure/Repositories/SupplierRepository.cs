using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly InventoryDbContext _context;

        public SupplierRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<Supplier>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }

        public async Task<Supplier?> GetSupplierById(int id)
        {
            return await _context.Suppliers.FindAsync(id);
        }

        public async Task<Supplier> CreateSupplier(Supplier supplier)
        {
            await _context.Suppliers.AddAsync(supplier);
            return supplier;
        }
    }
}
