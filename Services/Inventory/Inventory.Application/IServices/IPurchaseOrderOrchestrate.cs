using Inventory.Application.DTOs.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.IServices
{
    public interface IPurchaseOrderOrchestrate
    {
        Task<CreateConfirmInventoryAdjustmentDto> ConfirmPurchaseOrderAsync(CreateConfirmInventoryAdjustmentDto input, int? managerId, int userId);
        Task<CreateCompletePurchaseOrderInputDto> CompletePurchaseOrderAsync(CreateCompletePurchaseOrderInputDto input, int? managerId, int userId);
        Task<CreateDraftPurchaseOrderInputDto> CreateDraftPurchaseOrderAsync(CreateDraftPurchaseOrderInputDto input, int? managerId, int userId);
        Task<HashSet<int>> GetAuthorizedLocationIdsAsync(int managerId);
    }
}
