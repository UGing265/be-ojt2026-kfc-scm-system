using Inventory.Application.DTOs;

namespace Inventory.Application.IServices;

public interface IUomService
{
    Task<IEnumerable<UomDto>> GetAllAsync();
}
