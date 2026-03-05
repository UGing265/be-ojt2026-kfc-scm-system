using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IProductLotRepository
{
    Task<IEnumerable<ProductLot>> GetAllAsync();
}
