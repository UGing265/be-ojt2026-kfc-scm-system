using Inventory.Application.DTOs;
using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface ITransferOrderItemRepository
{
    Task<IEnumerable<TransferOrderItem>> GetAllAsync();
}
