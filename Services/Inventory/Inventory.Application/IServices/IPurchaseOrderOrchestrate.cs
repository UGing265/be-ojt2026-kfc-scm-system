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
        Task<int> CreateDraftPurchaseOrderAsync(CreateDraftPurchaseOrderInputDto input);
        Task<int> ConfirmPurchaseOrderAsync(CreateConfirmPurchaseOrderInputDto input);
        Task<int> CompletePurchaseOrderAsync(string poNo);
    }
}
