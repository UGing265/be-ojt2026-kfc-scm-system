using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly InventoryDbContext _context;

    public CustomerRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Customer> CreateCustomerAsync(Customer request)
    {
        await _context.Customers.AddAsync(request);
        return request;
    }

    public async Task<Customer?> CustomerEmailExistAsync(string email)
    {
            return await _context.Customers
                .Where(c => c.Email == email)
                .Where(c => c.IsActive)
                .FirstOrDefaultAsync();
    }

    public async Task<Customer?> CustomerPhoneExistAsync(string phone)
    {
        return await _context.Customers
            .Where(c => c.Phone == phone)
            .Where(c => c.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<Customer?> GetCustomerByEmailAsync(string email)
    {
        return await _context.Customers
            .Where(c => c.Email == email)
            .Where(c => c.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        return await _context.Customers.FindAsync(id);
    }

    public async Task<(List<Customer> Customers, int TotalCount)> GetCustomersPaginatedAsync(int pageIndex, int pageSize)
    {
        var query = _context.Customers;
        var totalCount = await query.CountAsync();
        var customers = await query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (customers, totalCount);
    }

    public async Task<Customer?> ReactivateCustomerAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
        {
            return null;
        }
        customer.IsActive = true;
        _context.Customers.Update(customer);
        return customer;
    }

    public async Task<Customer?> SoftDeleteCustomerAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
        {
            return null;
        }
        customer.IsActive = false;
        _context.Customers.Update(customer);
        return customer;
    }

    public async Task<Customer> UpdateCustomerAsync(Customer request)
    {
        _context.Customers.Update(request);
         return await Task.FromResult(request);
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _context.Customers.FirstOrDefaultAsync(x => x.Id == id);
    }
}
