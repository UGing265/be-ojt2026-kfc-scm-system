using Inventory.Application.DTOs;

namespace Inventory.Application.IServices;

public interface ISaleOrderService
{
    // === Query ===
    Task<PagedResultDto<SaleOrderListItemDto>> GetAllAsync(string? status, int page, int pageSize);
    Task<SaleOrderDetailDto> GetByIdAsync(int id);
    Task<SaleOrderStatusCountDto> GetStatusCountAsync();

    // === CRUD Header ===
    Task<SaleOrderDetailDto> CreateAsync(CreateSaleOrderDto dto);
    Task<SaleOrderDetailDto> UpdateAsync(int id, UpdateSaleOrderDto dto);
    Task DeleteAsync(int id);

    // === CRUD Items ===
    Task<SaleOrderDetailDto> AddItemAsync(int orderId, SaleOrderItemUpsertDto dto);
    Task<SaleOrderDetailDto> UpdateItemAsync(int orderId, int itemId, SaleOrderItemUpsertDto dto);
    Task<SaleOrderDetailDto> DeleteItemAsync(int orderId, int itemId);

    // === Status workflow ===
    Task<SaleOrderDetailDto> CompleteAsync(int id);
    Task<SaleOrderDetailDto> CancelAsync(int id);
}
