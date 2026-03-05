using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
}
