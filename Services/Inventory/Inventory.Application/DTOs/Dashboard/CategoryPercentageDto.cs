using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Inventory.Application.DTOs.Dashboard
{
    public class CategoryPercentageDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    public class WarehouseInventoryByCategoryDto
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public int TotalCount { get; set; }
        public List<CategoryPercentageDto> CategoryBreakdown { get; set; } = new List<CategoryPercentageDto>();
    }
}
