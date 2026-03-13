namespace Inventory.Application.DTOs;

public class ProductLotDto
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    public string? LotNumber { get; set; }
    public DateTime? ExpirationDate { get; set; }
}
