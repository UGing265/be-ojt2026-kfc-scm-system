using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Inventory.Application.DTOs.Dashboard
{
    public class WarehouseInventoryDto
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public int TotalCount { get; set; }
        public List<ProductTypePercentageDto> ProductTypeBreakdown { get; set; } = new List<ProductTypePercentageDto>();
    }

    public class ProductTypePercentageDto
    {
        public string ProductType { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
    }
}
