using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IWarehouseRepository
{
    Task<IEnumerable<Warehouse>> GetAllAsync();
}
