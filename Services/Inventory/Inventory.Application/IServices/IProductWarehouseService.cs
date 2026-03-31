using Inventory.Application.DTOs.ProductWarehouse;

namespace Inventory.Application.IServices;

public interface IProductWarehouseService
{
    Task<List<ProductWarehouseDto>> GetAllAsync(int? managerId = null);
    Task<List<ProductWarehouseDto>> GetByWarehouseIdAsync(int warehouseId, int? managerId = null, int? userId = null);
    Task<ProductWarehouseDto> AddProductToWarehouseAsync(AddProductWarehouseDto request, int? userId, int? managerId);
    Task<bool> RemoveProductFromWarehouseAsync(int id, int? managerId = null, int? userId = null);
    Task<ProductWarehouseDto> ChangeStatusAsync(int id, bool isActive, int? managerId = null, int? userId = null);
}
