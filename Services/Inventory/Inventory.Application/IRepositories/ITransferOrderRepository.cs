using Inventory.Application.DTOs;
using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface ITransferOrderRepository
{
    Task<IEnumerable<TransferOrder>> GetAllAsync();
}
