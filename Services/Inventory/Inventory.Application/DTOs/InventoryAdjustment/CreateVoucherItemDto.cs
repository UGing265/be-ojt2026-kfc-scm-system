using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.DTOs.InventoryAdjustment
{
    public class CreateVoucherItemDto
    {
        public int InventoryId { get; set; }
        public decimal? CountedQty { get; set; } 
    }
}
