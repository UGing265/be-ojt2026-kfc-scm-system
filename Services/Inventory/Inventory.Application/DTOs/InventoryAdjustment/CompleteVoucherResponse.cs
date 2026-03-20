using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.DTOs.InventoryAdjustment
{
    public class CompleteVoucherResponse
    {
        public int TransactionId { get; set; }
        public int InventoryId { get; set; }
        public int ProductId { get; set; }
        public decimal SystemQty { get; set; }
        public decimal CountQty { get; set; }
        public decimal Different { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime CompletedAt { get; set; }
        public string Status { get; set; } 
        public int AssigneeId { get; set; }
        public string DocNo { get; set; }
        public int warehouseCode { get; set; }

    }

}
