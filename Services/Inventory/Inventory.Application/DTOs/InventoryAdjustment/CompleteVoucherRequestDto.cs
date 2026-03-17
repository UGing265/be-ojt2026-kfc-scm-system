using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.DTOs.InventoryAdjustment
{
    public class CompleteVoucherRequestDto
    {
        public CompleteAdjustmentDto Adjustment { get; set; }

        public List<StockTransaction> Transactions { get; set; }
    }
}
