using Inventory.Application.IServices;
using Inventory.Application.Services;
using Inventory.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Inventory.Application.DTOs.PurchaseOrder;

namespace Inventory.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class PurchaseOrdersController : ControllerBase
    {
        private readonly IPurchaseOrderService _purchaseOrderService;
        private readonly IPurchaseOrderOrchestrate _purchaseOrderOrchestrate;
        public PurchaseOrdersController(IPurchaseOrderService purchaseOrderService, IPurchaseOrderOrchestrate purchaseOrderOrchestrate)
        {
            _purchaseOrderService = purchaseOrderService;
            _purchaseOrderOrchestrate = purchaseOrderOrchestrate;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseOrder>>> GetAll()
        {
            var orders = await _purchaseOrderService.GetAllAsync();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PurchaseOrder>> GetById(int id)
        {
            var order = await _purchaseOrderService.GetByIdAsync(id);
            return Ok(order);
        }

        [HttpGet("supplier/{supplierId}")]
        public async Task<ActionResult<List<PurchaseOrder>>> GetBySupplierId(int supplierId)
        {
            var orders = await _purchaseOrderService.GetBySupplierIdAsync(supplierId);
            return Ok(orders);
        }

        [HttpGet("status/{status}")]
        public async Task<ActionResult<List<PurchaseOrder>>> GetByStatus(string status)
        {
            var orders = await _purchaseOrderService.GetByStatusAsync(status);
            return Ok(orders);
        }

        [HttpGet("created/{date}")]
        public async Task<ActionResult<List<PurchaseOrder>>> GetByCreatedAt(DateTime date)
        {
            var orders = await _purchaseOrderService.GetByCreatedAtAsync(date);
            return Ok(orders);
        }

        [HttpGet("confirmed/{date}")]
        public async Task<ActionResult<List<PurchaseOrder>>> GetByConfirmedAt(DateTime date)
        {
            var orders = await _purchaseOrderService.GetByConfirmedAtAsync(date);
            return Ok(orders);
        }

        [HttpGet("completed/{date}")]
        public async Task<ActionResult<List<PurchaseOrder>>> GetByCompletedAt(DateTime date)
        {
            var orders = await _purchaseOrderService.GetByCompletedAtAsync(date);
            return Ok(orders);
        }

        [HttpPost]
        public async Task<ActionResult> Add([FromBody] CreatePurchaseOrderDto dto)
        {
            await _purchaseOrderService.AddAsync(dto);
            return Ok("Purchase order created successfully.");
        }

        [HttpPut("{id}/supplier/{supplierId}")]
        public async Task<ActionResult> UpdateSupplier(int id, int supplierId)
        {
            await _purchaseOrderService.UpdateSupplierAsync(id, supplierId);
            return Ok("Supplier updated successfully.");
        }

        [HttpPut("{id}/status/{status}")]
        public async Task<ActionResult> UpdateStatus(int id, string status)
        {
            await _purchaseOrderService.UpdateStatusAsync(id, status);
            return Ok("Status updated successfully.");
        }
        //

        [HttpPost("draft")]
        public async Task<IActionResult> CreateDraftPurchaseOrder([FromBody] CreateDraftPurchaseOrderInputDto input)
        {
            if (input == null) return BadRequest("Invalid input");

            var poId = await _purchaseOrderOrchestrate.CreateDraftPurchaseOrderAsync(input);
            return Ok(new { PurchaseOrderId = poId });
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> ConfirmPurchaseOrder([FromBody] CreateConfirmPurchaseOrderInputDto input)
        {
            if (input == null) return BadRequest("Invalid input");

            var poId = await _purchaseOrderOrchestrate.ConfirmPurchaseOrderAsync(input);
            return Ok(new { PurchaseOrderId = poId });
        }
        [HttpPost("completed/{poNo}")]
        public async Task<IActionResult> CompletePurchaseOrder(string poNo)
        {
            if (string.IsNullOrWhiteSpace(poNo)) return BadRequest("PoNo is required");

            var poId = await _purchaseOrderOrchestrate.CompletePurchaseOrderAsync(poNo);
            return Ok(new { PurchaseOrderId = poId });
        }
    }
}

