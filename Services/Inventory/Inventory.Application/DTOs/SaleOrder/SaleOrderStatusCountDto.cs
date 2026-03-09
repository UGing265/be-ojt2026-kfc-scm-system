namespace Inventory.Application.DTOs;

public class SaleOrderStatusCountDto
{
    public int Pending { get; set; }
    public int Done { get; set; }
    public int Cancelled { get; set; }
}
