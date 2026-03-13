using Inventory.Application.DTOs;
using Inventory.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ScrapOrdersController : ControllerBase
{
    private readonly IScrapOrderService _scrapOrderService;

    public ScrapOrdersController(IScrapOrderService scrapOrderService)
    {
        _scrapOrderService = scrapOrderService;
    }

    /// <summary>
    /// Lấy tất cả phiếu scrap (không phân trang).
    /// </summary>
    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<ScrapOrderDto>>> GetAll(CancellationToken cancellationToken)
    {
        var list = await _scrapOrderService.GetAllAsync(cancellationToken);
        return Ok(list);
    }
}
