using Inventory.Application.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Swashbuckle.AspNetCore.Annotations;
using Inventory.Application.DTOs;
using Microsoft.AspNetCore.Http;

namespace Inventory.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
[SwaggerTag("Manage Customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await _customerService.GetAllAsync();
        return Ok(customers);
    }
}
