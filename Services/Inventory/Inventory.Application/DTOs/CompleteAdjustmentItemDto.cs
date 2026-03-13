using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.DTOs
{
    public class CompleteAdjustmentItemDto
    {
        public int TransactionId { get; set; }        
        public decimal Quantity { get; set; } 
    }
}
