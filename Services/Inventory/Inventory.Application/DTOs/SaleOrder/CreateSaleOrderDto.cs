namespace Inventory.Application.DTOs;

public class CreateSaleOrderDto
{
    public int CustomerId { get; set; }
    public List<CreateSaleOrderItemDto> Items { get; set; } = new();
}
