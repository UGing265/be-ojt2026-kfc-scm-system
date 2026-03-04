using Inventory.Application.DTOs;
using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IUomRepository
{
    Task<IEnumerable<Uom>> GetAllAsync();
    Task<Uom?> GetByIdAsync(int id);
}
