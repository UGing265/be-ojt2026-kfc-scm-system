using Inventory.Application.DTOs;
using Inventory.Application.DTOs.ScrapOrder;

namespace Inventory.Application.IServices;

public interface IScrapOrderService
{
    Task<PagedResultDto<ScrapOrderListItemDto>> GetAllAsync(string? status, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ScrapOrderDetailDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ScrapOrderStatusCountDto> GetStatusCountAsync(CancellationToken cancellationToken = default);
    Task<ScrapOrderDetailDto> CreateAsync(int managerId, CreateScrapOrderDto dto, CancellationToken cancellationToken = default);
    Task<ScrapOrderDetailDto> CheckAvailabilityAsync(int managerId, int id, CancellationToken cancellationToken = default);
    Task<ScrapOrderDetailDto> MarkDoneAsync(int managerId, int id, CancellationToken cancellationToken = default);
    Task<ScrapOrderDetailDto> CancelAsync(int managerId, int id, CancellationToken cancellationToken = default);
}
