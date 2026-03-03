using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
}
