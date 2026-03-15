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
        Task<int> CreateDraftPurchaseOrderAsync(CreateDraftPurchaseOrderInputDto input, int managerId);
        Task<int> ConfirmPurchaseOrderAsync(CreateCompletePurchaseOrderInputDto input, int managerId);
        Task<int> CompletePurchaseOrderAsync(CreateCompletePurchaseOrderInputDto input, int managerId);
        Task<int> CompletePurchaseOrderAsync(string poNo);
    }
}
