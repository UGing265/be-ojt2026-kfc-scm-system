namespace Inventory.Application.DTOs;

public class CreateDeliveryOrderDto
{
    public string DocumentType { get; set; } = "delivery"; // delivery | transfer
    public string? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }
    public string? Origin { get; set; }
    public int FromLocationId { get; set; }
    public int? ToLocationId { get; set; }
    public DateTime? PlannedDate { get; set; }
    public List<DeliveryOrderItemUpsertDto> Items { get; set; } = new();
}

public class UpdateDeliveryOrderDto
{
    public string? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }
    public string? Origin { get; set; }
    public int? FromLocationId { get; set; }
    public int? ToLocationId { get; set; }
    public DateTime? PlannedDate { get; set; }
}

public class DeliveryOrderItemUpsertDto
{
    public int ProductId { get; set; }
    public int UomId { get; set; }
    public decimal PlannedQty { get; set; }
    public int? LotId { get; set; }
    public int? FromLocationId { get; set; }
    public int? ToLocationId { get; set; }
}

public class DeliveryOrderListItemDto
{
    public int Id { get; set; }
    public string? DocumentNo { get; set; }
    public string? DocumentType { get; set; }
    public string? Status { get; set; }
    public string? Origin { get; set; }
    public int? FromLocationId { get; set; }
    public string? FromLocationName { get; set; }
    public int? ToLocationId { get; set; }
    public string? ToLocationName { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class DeliveryOrderItemDto
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public int? UomId { get; set; }
    public string? UomName { get; set; }
    public int? FromLocationId { get; set; }
    public string? FromLocationName { get; set; }
    public int? ToLocationId { get; set; }
    public string? ToLocationName { get; set; }
    public int? LotId { get; set; }
    public decimal? PlannedQty { get; set; }
    public decimal? ReservedQty { get; set; }
    public decimal? ActualQty { get; set; }
    public string? Status { get; set; }
    public DateTime? PlannedDate { get; set; }
}

public class DeliveryOrderDetailDto
{
    public int Id { get; set; }
    public string? DocumentNo { get; set; }
    public string? DocumentType { get; set; }
    public string? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }
    public string? Origin { get; set; }
    public int? FromLocationId { get; set; }
    public string? FromLocationName { get; set; }
    public int? ToLocationId { get; set; }
    public string? ToLocationName { get; set; }
    public string? Status { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public List<DeliveryOrderItemDto> Items { get; set; } = new();
}

public class DeliveryOrderStatusCountDto
{
    public int Draft { get; set; }
    public int Waiting { get; set; }
    public int Ready { get; set; }
    public int Done { get; set; }
    public int Cancelled { get; set; }
}
