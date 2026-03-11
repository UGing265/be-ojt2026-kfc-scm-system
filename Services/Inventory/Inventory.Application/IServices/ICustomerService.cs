using Inventory.Application.DTOs.Common;
using Inventory.Application.DTOs.Customer;

namespace Inventory.Application.IServices;

public interface ICustomerService
{
    Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request);
    Task<CustomerDto> UpdateCustomerAsync(UpdateCustomerRequest request, int id);
    Task<bool> SoftDeleteCustomerAsync(int id);
    Task<bool> ReactivateCustomerAsync(int id);
    Task<CustomerDto> GetCustomerByEmailAsync(string request);
    Task<PagedResponse<CustomerDto>> GetCustomersPaginatedAsync(int pageIndex, int pageSize);
}
