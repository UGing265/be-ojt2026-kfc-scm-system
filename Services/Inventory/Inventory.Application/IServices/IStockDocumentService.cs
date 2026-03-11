using Inventory.Application.DTOs;

namespace Inventory.Application.IServices
{
    public interface IStockDocumentService
    {
        Task<PagedResultDto<StockDocumentListItemDto>> GetStockDocumentsAsync(string? status, string? documentType, int page = 1, int pageSize = 5);
        Task<StockDocumentDetailDto> GetStockDocumentByIdAsync(int id);
        Task<StockDocumentStatusCountDto> GetStatusCountAsync(string? documentType);
        Task<StockDocumentDetailDto> UpdateLocationAsync(int id, UpdateStockDocumentLocationDto dto);
    }
}
