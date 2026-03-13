using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services;

public class ScrapOrderService : IScrapOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public ScrapOrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<IEnumerable<ScrapOrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _unitOfWork.ScrapOrder.GetAllAsync(cancellationToken);
        return orders.Select(MapToDto).ToList();
    }

    private static ScrapOrderDto MapToDto(ScrapOrder order)
    {
        return new ScrapOrderDto
        {
            Id = order.Id,
            ScrapNo = order.ScrapNo,
            WarehouseId = order.WarehouseId,
            LocationId = order.LocationId,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            ConfirmedAt = order.ConfirmedAt,
            CompletedAt = order.CompletedAt,
            Items = order.ScrapOrderItems?.Select(i => new ScrapOrderItemDto
            {
                Id = i.Id,
                ScrapOrderId = i.ScrapOrderId,
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UomId = i.UomId,
                LotId = i.LotId,
                Reason = i.Reason
            }).ToList() ?? new List<ScrapOrderItemDto>()
        };
    }
}
