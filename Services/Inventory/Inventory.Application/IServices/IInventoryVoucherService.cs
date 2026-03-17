using Inventory.Application.DTOs.InventoryAdjustment;
using Inventory.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Application.IServices
{
    public interface IInventoryVoucherService
    {
        //Task<List<Location>> GetLocationsByManagerId(int? managerId, int? userId);
        Task<List<CurrentInventory>> GetCurrentInventoriesByManagerOrUser(
       int? managerId, int? userId, int? warehouseId = null);
        Task<List<CreateVoucherResponse>> CreateInventoryVoucher(
      List<int> currentInventoryIds, int? managerId, int? userId);

        Task<List<CompleteVoucherResponse>> CompleteInventoryVoucher(
            CompleteAdjustmentDto request, int? managerId, int? userId);
        Task<List<Location>> GetLocationsByManagerId(int? managerId, int? userId, int? warehouseId = null);
       
    }
}
