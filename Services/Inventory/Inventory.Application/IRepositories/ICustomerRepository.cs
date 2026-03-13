using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface ICustomerRepository
{
    //crud
    Task<Customer> CreateCustomerAsync(Customer request);
    Task<Customer> UpdateCustomerAsync(Customer request);
    Task<Customer?> SoftDeleteCustomerAsync(int id);
    Task<Customer?> ReactivateCustomerAsync(int id);
    Task <Customer?> GetCustomerByEmailAsync(string email);
    Task<Customer?> GetCustomerByIdAsync(int id);
    Task<(List<Customer> Customers, int TotalCount)> GetCustomersPaginatedAsync(int pageIndex, int pageSize);


    //misc
    Task<Customer?> CustomerPhoneExistAsync(string phone);
    Task<Customer?> CustomerEmailExistAsync(string email);
}
