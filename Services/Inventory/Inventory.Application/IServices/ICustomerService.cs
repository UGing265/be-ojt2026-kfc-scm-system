using Inventory.Application.DTOs;

namespace Inventory.Application.IServices;

public interface ICustomerService
{
    Task<IEnumerable<CustomerDto>> GetAllAsync();
}
