using Inventory.Application.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UomsController : ControllerBase
{
    private readonly IUomService _uomService;

    public UomsController(IUomService uomService)
    {
        _uomService = uomService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var uoms = await _uomService.GetAllAsync();
        return Ok(uoms);
    }
}
