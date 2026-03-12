using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class ProductLotRepository : IProductLotRepository
    {
        private readonly InventoryDbContext _context;

        public ProductLotRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<ProductLot>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }

        public async Task<ProductLot?> GetProductLotByLotIdAndProductId(int productId, int lotId)
        {
            var productLot = await _context.ProductLots
                .FirstOrDefaultAsync(pl => pl.ProductId == productId && pl.Id == lotId);
            return productLot;
        }
        public async Task<ProductLot> CreateProductLot(ProductLot productLot)
        {
            await _context.ProductLots.AddAsync(productLot);
            return productLot;
        }
        public async Task<ProductLot?> GetByIdAsync(int id)
        {
            return await _context.ProductLots.FindAsync(id);
        }
    }
}
