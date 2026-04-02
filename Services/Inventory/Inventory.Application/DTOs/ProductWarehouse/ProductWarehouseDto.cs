namespace Inventory.Application.DTOs.ProductWarehouse;

public class ProductWarehouseDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int? BaseUomId { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public bool? IsActive { get; set; }
    public DateTime? CreatedAt { get; set; }
    public int? CreatedById { get; set; }
}
