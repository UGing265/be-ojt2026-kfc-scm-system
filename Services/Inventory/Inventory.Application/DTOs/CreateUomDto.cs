using Inventory.Domain.Common.Constants;

namespace Inventory.Application.DTOs;

public class CreateUomDto
{
    public string Name { get; set; } = null!;
    public UomCategory Category { get; set; }
    public decimal ConversionRatio { get; set; }
}
