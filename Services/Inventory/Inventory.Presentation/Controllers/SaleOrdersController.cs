using Inventory.Application.DTOs;
using Inventory.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Inventory.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
[SwaggerTag("Manage Sale Orders")]
public class SaleOrdersController : ControllerBase
{
    private readonly ISaleOrderService _saleOrderService;

    public SaleOrdersController(ISaleOrderService saleOrderService)
    {
        _saleOrderService = saleOrderService;
    }

    [HttpGet]
    [SwaggerOperation("Get a paginated list of sale orders.", "Requires authentication. Optionally filter by status.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResultDto<SaleOrderListItemDto>>> GetSaleOrders(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (pageSize > 20) pageSize = 20;
        var result = await _saleOrderService.GetAllAsync(status, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [SwaggerOperation("Get details of a specific sale order by ID.", "Requires authentication.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SaleOrderDetailDto>> GetSaleOrder(int id)
    {
        var result = await _saleOrderService.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpGet("status-count")]
    [SwaggerOperation("Get the count of sale orders by status.", "Requires authentication.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SaleOrderStatusCountDto>> GetStatusCount()
    {
        var result = await _saleOrderService.GetStatusCountAsync();
        return Ok(result);
    }

    [HttpPost]
    [SwaggerOperation("Create a new sale order.", "Requires authentication. Status will be 'pending'.")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateSaleOrder([FromBody] CreateSaleOrderDto dto)
    {
        await _saleOrderService.CreateAsync(dto);
        return StatusCode(201, new { message = "Sale order created successfully" });
    }

    [HttpPut("{id}")]
    [SwaggerOperation("Update the header of a sale order.", "Requires authentication. Only allowed when status is 'pending'.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSaleOrderHeader(int id, [FromBody] UpdateSaleOrderDto dto)
    {
        await _saleOrderService.UpdateAsync(id, dto);
        return Ok(new { message = "Sale order updated successfully" });
    }

    [HttpDelete("{id}")]
    [SwaggerOperation("Delete a sale order.", "Requires authentication. Only allowed when status is 'pending'.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSaleOrder(int id)
    {
        await _saleOrderService.DeleteAsync(id);
        return Ok(new { message = "Sale order deleted successfully" });
    }

    // ===== ITEMS =====

    [HttpPost("{id}/items")]
    [SwaggerOperation("Add an item to a sale order.", "Requires authentication. Only allowed when status is 'pending'.")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddItem(int id, [FromBody] SaleOrderItemUpsertDto dto)
    {
        await _saleOrderService.AddItemAsync(id, dto);
        return StatusCode(201, new { message = "Item added to sale order successfully" });
    }

    [HttpPut("{id}/items/{itemId}")]
    [SwaggerOperation("Update an item in a sale order.", "Requires authentication. Only allowed when status is 'pending'.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateItem(int id, int itemId, [FromBody] SaleOrderItemUpsertDto dto)
    {
        await _saleOrderService.UpdateItemAsync(id, itemId, dto);
        return Ok(new { message = "Sale order item updated successfully" });
    }

    [HttpDelete("{id}/items/{itemId}")]
    [SwaggerOperation("Delete an item from a sale order.", "Requires authentication. Only allowed when status is 'pending'.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteItem(int id, int itemId)
    {
        await _saleOrderService.DeleteItemAsync(id, itemId);
        return Ok(new { message = "Sale order item deleted successfully" });
    }

    // ===== STATUS WORKFLOW =====

    [HttpPost("{id}/complete")]
    [SwaggerOperation("Complete the sale order (pending -> done).", "Requires authentication. Will check inventory and deduct stock.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompleteSaleOrder(int id)
    {
        await _saleOrderService.CompleteAsync(id);
        return Ok(new { message = "Sale order completed successfully" });
    }

    [HttpPost("{id}/cancel")]
    [SwaggerOperation("Cancel the sale order (pending -> cancelled).", "Requires authentication. No stock will be deducted.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelSaleOrder(int id)
    {
        await _saleOrderService.CancelAsync(id);
        return Ok(new { message = "Sale order cancelled successfully" });
    }
}
