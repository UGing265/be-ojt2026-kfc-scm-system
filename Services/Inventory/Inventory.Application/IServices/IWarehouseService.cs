using Inventory.Domain.Entities;

namespace Inventory.Application.IServices;

public interface IWarehouseService
{
    Task<IEnumerable<Warehouse>> GetAllAsync();
}
