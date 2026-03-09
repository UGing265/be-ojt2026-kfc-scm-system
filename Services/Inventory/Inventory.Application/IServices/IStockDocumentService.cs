using Inventory.Application.DTOs;

namespace Inventory.Application.IServices
{
    public interface IStockDocumentService
    {
        Task<PagedResultDto<DeliveryOrderListItemDto>> GetDeliveryOrdersAsync(string? status, string? documentType, int page = 1, int pageSize = 5);
        Task<DeliveryOrderDetailDto> GetDeliveryOrderByIdAsync(int id);
        Task<DeliveryOrderDetailDto> CreateDeliveryOrderAsync(CreateDeliveryOrderDto dto);
        Task<DeliveryOrderDetailDto> UpdateDeliveryOrderAsync(int id, UpdateDeliveryOrderDto dto);
        Task DeleteDeliveryOrderAsync(int id);

        Task<DeliveryOrderDetailDto> AddItemAsync(int documentId, DeliveryOrderItemUpsertDto dto);
        Task<DeliveryOrderDetailDto> UpdateItemAsync(int documentId, int itemId, DeliveryOrderItemUpsertDto dto);
        Task<DeliveryOrderDetailDto> DeleteItemAsync(int documentId, int itemId);

        Task<DeliveryOrderDetailDto> MarkWaitingAsync(int id);
        Task<DeliveryOrderDetailDto> MarkReadyAsync(int id);
        Task<DeliveryOrderDetailDto> ConfirmAsync(int id);
        Task<DeliveryOrderDetailDto> CancelAsync(int id);

        Task<DeliveryOrderStatusCountDto> GetStatusCountAsync(string? documentType);
    }
}
