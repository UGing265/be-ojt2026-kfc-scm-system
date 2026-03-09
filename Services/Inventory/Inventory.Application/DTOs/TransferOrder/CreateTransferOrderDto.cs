namespace Inventory.Application.DTOs;

public class CreateTransferOrderDto
{
    public int FromLocationId { get; set; }
    public int ToLocationId { get; set; }
    public List<CreateTransferOrderItemDto> Items { get; set; } = new();
}
