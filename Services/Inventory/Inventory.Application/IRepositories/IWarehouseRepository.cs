using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IWarehouseRepository
{
    Task<IEnumerable<Warehouse>> GetAllAsync();

    Task<Warehouse?> GetByIdAsync(int id);

    Task<Warehouse?> GetByCodeAsync(string warehouseCode);

    Task UpdateAsync(Warehouse warehouse);

    Task SetActiveStatusAsync(Warehouse warehouse, bool isActive);

    Task AddAsync(Warehouse warehouse);

    Task DeleteAsync(Warehouse warehouse);
}
