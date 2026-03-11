using Inventory.Application.DTOs.Common;
using Inventory.Application.DTOs.Customer;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomerService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request)
    {
        //check if customer phone already exists
        var existingCustomerByPhone = await _unitOfWork.Customer.CustomerPhoneExistAsync(request.phone);
        if (existingCustomerByPhone != null)
            throw new InvalidOperationException($"Customer with phone {request.phone} already exists.");

        //check if customer email already exists
        var existingCustomerByEmail = await _unitOfWork.Customer.CustomerEmailExistAsync(request.email);
        if (existingCustomerByEmail != null)
            throw new InvalidOperationException($"Customer with email {request.email} already exists.");


        var customer = new Customer 
        {
            CustomerName = request.customerName,
            Phone = request.phone,
            Email = request.email,
            Address = request.address,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };
        
        await _unitOfWork.Customer.CreateCustomerAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        return new CustomerDto
        {
            Id = customer.Id,
            CustomerName = customer.CustomerName,
            Phone = customer.Phone,
            Email = customer.Email,
            Address = customer.Address,
            IsActive = customer.IsActive,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        };
    }

    public async Task<bool> ReactivateCustomerAsync(int id)
    {
        var customer = await _unitOfWork.Customer.ReactivateCustomerAsync(id);
        if (customer == null)
            throw new KeyNotFoundException($"Customer with id {id} not found.");

        await _unitOfWork.SaveChangesAsync();
        return await Task.FromResult(true);
    }

    public async Task<bool> SoftDeleteCustomerAsync(int id)
    {
        var customer = await _unitOfWork.Customer.SoftDeleteCustomerAsync(id);
        if (customer == null)
            throw new KeyNotFoundException($"Customer with id {id} not found.");

        await _unitOfWork.SaveChangesAsync();
        return await Task.FromResult(true);
    }

    public async Task<CustomerDto> UpdateCustomerAsync(UpdateCustomerRequest request, int id)
    {
        var customer = await _unitOfWork.Customer.GetCustomerByIdAsync(id) ?? throw new KeyNotFoundException($"Customer with id {id} not found.");

        //check if new phone already exists
        var existingCustomerByPhone = await _unitOfWork.Customer.CustomerPhoneExistAsync(request.phone);
        if (existingCustomerByPhone != null && existingCustomerByPhone.Id != customer.Id)
            throw new InvalidOperationException($"Customer with phone {request.phone} already exists.");
        //check if new email already exists
        var existingCustomerByEmail = await _unitOfWork.Customer.CustomerEmailExistAsync(request.email);
        if (existingCustomerByEmail != null && existingCustomerByEmail.Id != customer.Id)
            throw new InvalidOperationException($"Customer with email {request.email} already exists.");

        customer.CustomerName = request.customerName;
        customer.Phone = request.phone;
        customer.Email = request.email;
        customer.Address = request.address;
        customer.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Customer.UpdateCustomerAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        return new CustomerDto
        {
            Id = customer.Id,
            CustomerName = customer.CustomerName,
            Phone = customer.Phone,
            Email = customer.Email,
            Address = customer.Address,
            IsActive = customer.IsActive,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        };
    }

    public async Task<CustomerDto> GetCustomerByEmailAsync(string request)
    {
        var customer = await _unitOfWork.Customer.GetCustomerByEmailAsync(request);
        if (customer == null)
            throw new KeyNotFoundException($"Customer with email {request} not found.");

        return new CustomerDto
            {
            Id = customer.Id,
            CustomerName = customer.CustomerName,
            Phone = customer.Phone,
            Email = customer.Email,
            Address = customer.Address,
            IsActive = customer.IsActive,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        };
    }

    public async Task<PagedResponse<CustomerDto>> GetCustomersPaginatedAsync(int pageIndex, int pageSize)
    {
        var (customers, totalCount) = await _unitOfWork.Customer.GetCustomersPaginatedAsync(pageIndex, pageSize);

        var mappedCustomers = customers.Select(customer => new CustomerDto
        {
            Id = customer.Id,
            CustomerName = customer.CustomerName,
            Phone = customer.Phone,
            Email = customer.Email,
            Address = customer.Address,
            IsActive = customer.IsActive,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        }).ToList();

        return new PagedResponse<CustomerDto>
        {
            Data = mappedCustomers,
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
