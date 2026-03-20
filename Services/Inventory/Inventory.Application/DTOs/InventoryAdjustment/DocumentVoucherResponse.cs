using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.DTOs.InventoryAdjustment
{
    public class DocumentVoucherResponse
    {
        public string DocNo { get; set; } = string.Empty;
        public int WarehouseCode { get; set; }
        public List<CompleteVoucherResponse> Transactions { get; set; } = new();
    }

}
