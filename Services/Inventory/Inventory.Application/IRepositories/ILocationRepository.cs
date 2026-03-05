using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface ILocationRepository
{
    Task<IEnumerable<Location>> GetAllAsync();
}
