using Inventory.Application.DTOs;

namespace Inventory.Application.IServices;

public interface ITransferOrderService
{
    // === Query ===
    Task<PagedResultDto<TransferOrderListItemDto>> GetAllAsync(string? status, int page, int pageSize);
    Task<TransferOrderDetailDto> GetByIdAsync(int id);
    Task<TransferOrderStatusCountDto> GetStatusCountAsync();

    // === CRUD Header ===
    Task<TransferOrderDetailDto> CreateAsync(CreateTransferOrderDto dto);
    Task<TransferOrderDetailDto> UpdateAsync(int id, UpdateTransferOrderDto dto);
    Task DeleteAsync(int id);

    // === CRUD Items ===
    Task<TransferOrderDetailDto> AddItemAsync(int orderId, TransferOrderItemUpsertDto dto);
    Task<TransferOrderDetailDto> UpdateItemAsync(int orderId, int itemId, TransferOrderItemUpsertDto dto);
    Task<TransferOrderDetailDto> DeleteItemAsync(int orderId, int itemId);

    // === Status workflow ===
    Task<TransferOrderDetailDto> CompleteAsync(int id);
    Task<TransferOrderDetailDto> CancelAsync(int id);
}
