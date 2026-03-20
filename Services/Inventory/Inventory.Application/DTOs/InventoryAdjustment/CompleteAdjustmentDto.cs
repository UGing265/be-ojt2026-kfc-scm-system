using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.DTOs.InventoryAdjustment
{
    public class CompleteAdjustmentDto
    {
        public string Origin { get; set; } = string.Empty;
        public int? AssigneeId { get; set; }
        public List<CompleteAdjustmentItemDto> CompleteAdjustmentLists { get; set; } = new();
    }

}
