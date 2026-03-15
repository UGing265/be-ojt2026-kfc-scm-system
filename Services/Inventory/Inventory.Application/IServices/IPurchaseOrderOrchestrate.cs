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
        Task<CreateCompletePurchaseOrderInputDto> ConfirmPurchaseOrderAsync(CreateCompletePurchaseOrderInputDto input, int managerId);
        Task<CreateCompletePurchaseOrderInputDto> CompletePurchaseOrderAsync(CreateCompletePurchaseOrderInputDto input, int managerId);
     Task<CreateDraftPurchaseOrderInputDto> CreateDraftPurchaseOrderAsync(CreateDraftPurchaseOrderInputDto input, int managerId);
        Task<int> CompletePurchaseOrderAsync(string poNo);
    }
}
