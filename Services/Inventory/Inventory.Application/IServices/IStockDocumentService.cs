using Inventory.Application.DTOs;

namespace Inventory.Application.IServices
{
    public interface IStockDocumentService
    {
        Task<PagedResultDto<StockDocumentListItemDto>> GetStockDocumentsAsync(int managerId, string? status, string? documentType, int page = 1, int pageSize = 5);
        Task<StockDocumentDetailDto> GetStockDocumentByIdAsync(int managerId, int id);
        Task<StockDocumentStatusCountDto> GetStatusCountAsync(int managerId, string? documentType);
    }
}
