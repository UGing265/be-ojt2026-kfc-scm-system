using Inventory.Domain.Common.Constants;

namespace Inventory.Application.DTOs;

public class CreateBaseUomDto
{
    public string Name { get; set; } = null!;
    public UomCategory Category { get; set; }
}
