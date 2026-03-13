using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.DTOs.PurchaseOrder
{
    public class CreateDraftPurchaseOrderInputDto
    {
        public int SupplierId { get; set; }
        public DateTime PlannedDate { get; set; }
        public string PoNo { get; set; }
        public int? ToLocationId { get; set; }

        public List<CreateDraftPurchaseOrderItemDto> Items { get; set; }
    }
}
