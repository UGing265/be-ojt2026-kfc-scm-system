using Inventory.Application.DTOs;
using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface ISaleOrderRepository
{
    Task<IEnumerable<SaleOrder>> GetAllAsync();
}
