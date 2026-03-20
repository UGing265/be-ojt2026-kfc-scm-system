using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.DTOs.Dashboard
{
    public class WarehouseInventoryDto
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public int TotalCount { get; set; }
        public List<LocationInventoryDto> Locations { get; set; } = new List<LocationInventoryDto>();
    }

    public class LocationInventoryDto
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public int Count { get; set; }
        public List<ProductTypeCountDto> ProductTypeCounts { get; set; } = new List<ProductTypeCountDto>();
    }

    public class ProductTypeCountDto
    {
        public string ProductType { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
