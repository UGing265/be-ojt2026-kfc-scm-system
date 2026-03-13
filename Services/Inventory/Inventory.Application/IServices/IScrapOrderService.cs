using Inventory.Application.DTOs;

namespace Inventory.Application.IServices;

public interface IScrapOrderService
{
    Task<IEnumerable<ScrapOrderDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
