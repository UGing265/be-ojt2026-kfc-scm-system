namespace Inventory.Application.DTOs;

public class SaleOrderListItemDto
{
    public int Id { get; set; }
    public string? OrderNo { get; set; }
    public int CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public int? FromLocationId { get; set; }
    public int? ToLocationId { get; set; }
    public string? Status { get; set; }
    public decimal? TotalAmount { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
