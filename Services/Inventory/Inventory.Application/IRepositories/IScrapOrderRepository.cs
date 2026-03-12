using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IScrapOrderRepository
{
    Task<IEnumerable<ScrapOrder>> GetAllAsync(CancellationToken cancellationToken = default);
}
