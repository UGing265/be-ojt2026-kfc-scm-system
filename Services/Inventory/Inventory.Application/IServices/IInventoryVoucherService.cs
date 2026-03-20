using Inventory.Application.DTOs.InventoryAdjustment;
using Inventory.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Application.IServices
{
    public interface IInventoryVoucherService
    {
        Task<List<CurrentInventory>> GetCurrentInventoriesByManagerOrUser(
       int? managerId, int? userId, int? warehouseId = null);
        Task<List<CreateVoucherResponse>> CreateInventoryVoucher(
          CreateVoucherRequest request, int? managerId, int? userId);

        Task<List<CompleteVoucherResponse>> CompleteInventoryVoucher(
            CompleteAdjustmentDto request, int? managerId, int? userId);
        Task<List<Location>> GetLocationsByManagerId(int? managerId, int? userId, int? warehouseId = null);
        Task<List<DocumentVoucherResponse>> GetInventoryAdjustmentsForManagerAsync(
       int userId, int? managerId, string? status = null, int? lotId = null, int? locationId = null, int? warehouseId = null);
        Task<List<DocumentVoucherResponse>> GetInventoryAdjustmentByAssigneeIdAsync(
        int assigneeId, string? status = null, int? lotId = null, int? locationId = null, int? warehouseId = null);
        Task ClearAllDraftAdjustmentsAsync();
        Task ClearByTransactionAsync(int transactionId);
    }
}
