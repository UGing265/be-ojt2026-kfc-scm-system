using Inventory.Domain.Entities;

namespace Inventory.Application.IServices
{
    public interface IInventoryVoucherService
    {
        Task<StockTransaction> CreateInventoryVoucher(int currentInventoryId);
        Task<StockTransaction> CompleteInventoryVoucher(int transactionId, decimal countedQty, string origin);
    }
}
