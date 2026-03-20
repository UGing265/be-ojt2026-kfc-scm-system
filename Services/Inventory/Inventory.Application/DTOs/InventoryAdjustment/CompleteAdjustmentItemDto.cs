using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.DTOs.InventoryAdjustment
{
    public class CompleteAdjustmentItemDto
    {
        public int InventoryId { get; set; }
        public int Quantity { get; set; }
        public int TransactionId { get; set; }  
    }
}
