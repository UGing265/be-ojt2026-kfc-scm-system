using Inventory.Application.DTOs;
using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IStockDocumentRepository
{
    Task<IEnumerable<StockDocument>> GetAllAsync();
}
