using Inventory.Application.DTOs;
using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IStockTransactionRepository
{
    Task<IEnumerable<StockTransaction>> GetAllAsync();
}
