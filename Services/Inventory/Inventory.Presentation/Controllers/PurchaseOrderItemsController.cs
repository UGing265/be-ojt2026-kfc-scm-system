using Inventory.Application.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PurchaseOrderItemsController : ControllerBase
{
    private readonly IPurchaseOrderItemService _service;

    public PurchaseOrderItemsController(IPurchaseOrderItemService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _service.GetAllAsync();
        return Ok(items);
    }
}
