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
        [JsonPropertyOrder(1)]
        public int WarehouseId { get; set; }
        
        [JsonPropertyOrder(2)]
        public string WarehouseName { get; set; } = string.Empty;
        
        [JsonPropertyOrder(3)]
        public List<ProductTypeCountDto> WarehouseProductTypeTotals { get; set; } = new List<ProductTypeCountDto>();
        
        [JsonPropertyOrder(4)]
        public int TotalCount { get; set; }
        
        [JsonPropertyOrder(5)]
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
