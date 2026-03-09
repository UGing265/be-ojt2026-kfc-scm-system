using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface ICustomerRepository
{
    Task<IEnumerable<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
}
