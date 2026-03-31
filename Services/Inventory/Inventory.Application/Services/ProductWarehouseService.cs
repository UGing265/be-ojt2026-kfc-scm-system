using Inventory.Application.DTOs.ProductWarehouse;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;

namespace Inventory.Application.Services;

public class ProductWarehouseService : IProductWarehouseService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductWarehouseService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ProductWarehouseDto>> GetAllAsync(int? managerId = null)
    {
        var entities = await _unitOfWork.ProductWarehouse.GetAllAsync(managerId);
        return entities.Select(x => new ProductWarehouseDto
        {
            Id = x.Id,
            ProductId = x.ProductId,
            ProductName = x.Product?.Name ?? string.Empty,
            BaseUomId = x.Product?.BaseUomId,
            WarehouseId = x.WarehouseId,
            WarehouseName = x.Warehouse?.Name ?? string.Empty,
            IsActive = x.IsActive,
            CreatedAt = x.CreatedAt,
            CreatedById = x.CreatedById
        }).ToList();
    }

    public async Task<List<ProductWarehouseDto>> GetByWarehouseIdAsync(int warehouseId, int? managerId = null, int? userId = null)
    {
        var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(warehouseId);
        if (warehouse == null)
            throw new KeyNotFoundException($"Không tìm thấy kho ID {warehouseId}");

        if (warehouse.ManagerId != managerId && warehouse.ManagerId != userId)
        {
            throw new UnauthorizedAccessException("Bạn không có quyền xem dữ liệu của kho này do không phải quản lý của kho.");
        }

        var entities = await _unitOfWork.ProductWarehouse.GetByWarehouseIdAsync(warehouseId);
        return entities.Select(x => new ProductWarehouseDto
        {
            Id = x.Id,
            ProductId = x.ProductId,
            ProductName = x.Product?.Name ?? string.Empty,
            BaseUomId = x.Product?.BaseUomId,
            WarehouseId = x.WarehouseId,
            WarehouseName = x.Warehouse?.Name ?? string.Empty,
            IsActive = x.IsActive,
            CreatedAt = x.CreatedAt,
            CreatedById = x.CreatedById
        }).ToList();
    }

    public async Task<ProductWarehouseDto> AddProductToWarehouseAsync(AddProductWarehouseDto request, int? userId, int? managerId)
    {
        // 1. Validate Product
        var product = await _unitOfWork.Product.GetByIdAsync(request.ProductId);
        if (product == null)
            throw new KeyNotFoundException($"Không tìm thấy sản phẩm ID {request.ProductId}");

        // 2. Validate Warehouse
        var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(request.WarehouseId);
        if (warehouse == null)
            throw new KeyNotFoundException($"Không tìm thấy kho ID {request.WarehouseId}");

        // 3. Authorization Check
        if (warehouse.ManagerId != managerId && warehouse.ManagerId != userId)
        {
            throw new UnauthorizedAccessException("Bạn không có quyền thao tác trên kho này vì bạn không phải quản lý của kho.");
        }

        // 4. Check exist
        var exist = await _unitOfWork.ProductWarehouse.GetByProductAndWarehouseAsync(request.ProductId, request.WarehouseId);
        if (exist != null)
        {
            throw new InvalidOperationException($"Sản phẩm này đã tồn tại trong kho (có thể đang bị vô hiệu hóa), vui lòng dùng tính năng sửa trạng thái để thay đổi.");
        }

        // 5. Create
        var newEntity = new Domain.Entities.ProductWarehouse
        {
            ProductId = request.ProductId,
            WarehouseId = request.WarehouseId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedById = userId ?? managerId
        };

        await _unitOfWork.ProductWarehouse.AddAsync(newEntity);
        await _unitOfWork.SaveChangesAsync();

        return await GetDtoById(newEntity.Id);
    }

    public async Task<bool> RemoveProductFromWarehouseAsync(int id, int? managerId = null, int? userId = null)
    {
        var entity = await _unitOfWork.ProductWarehouse.GetByIdAsync(id);
        if (entity == null)
            throw new KeyNotFoundException($"Không tìm thấy sản phẩm trong kho với ID {id}");

        if (entity.Warehouse.ManagerId != managerId && entity.Warehouse.ManagerId != userId)
        {
            throw new UnauthorizedAccessException("Bạn không có quyền thao tác trên kho này do không phải quản lý của kho.");
        }

        entity.IsActive = false;
        await _unitOfWork.ProductWarehouse.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<ProductWarehouseDto> ChangeStatusAsync(int id, bool isActive, int? managerId = null, int? userId = null)
    {
        var entity = await _unitOfWork.ProductWarehouse.GetByIdAsync(id);
        if (entity == null)
            throw new KeyNotFoundException($"Không tìm thấy sản phẩm trong kho với ID {id}");

        if (entity.Warehouse.ManagerId != managerId && entity.Warehouse.ManagerId != userId)
        {
            throw new UnauthorizedAccessException("Bạn không có quyền thao tác trên kho này do không phải quản lý của kho.");
        }

        entity.IsActive = isActive;
        await _unitOfWork.ProductWarehouse.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        
        return await GetDtoById(entity.Id);
    }

    private async Task<ProductWarehouseDto> GetDtoById(int id)
    {
        var x = await _unitOfWork.ProductWarehouse.GetByIdAsync(id);
        if(x == null) throw new KeyNotFoundException("Lỗi kho khởi tạo dto");
        
        return new ProductWarehouseDto
        {
            Id = x.Id,
            ProductId = x.ProductId,
            ProductName = x.Product?.Name ?? string.Empty,
            BaseUomId = x.Product?.BaseUomId,
            WarehouseId = x.WarehouseId,
            WarehouseName = x.Warehouse?.Name ?? string.Empty,
            IsActive = x.IsActive,
            CreatedAt = x.CreatedAt,
            CreatedById = x.CreatedById
        };
    }
}
