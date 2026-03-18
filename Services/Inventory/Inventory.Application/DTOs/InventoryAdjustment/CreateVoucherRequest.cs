using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.DTOs.InventoryAdjustment
{
    public class CreateVoucherRequest
    {
        public List<CreateVoucherItemDto> Items { get; set; } = new();
        public int? AssigneeId { get; set; }

    }

}
