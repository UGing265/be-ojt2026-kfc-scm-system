using Inventory.Application.DTOs;
using Inventory.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DeliveryOrdersController : ControllerBase
    {
        private readonly IStockDocumentService _stockDocumentService;

        public DeliveryOrdersController(IStockDocumentService stockDocumentService)
        {
            _stockDocumentService = stockDocumentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? status, [FromQuery] string? documentType)
        {
            var result = await _stockDocumentService.GetDeliveryOrdersAsync(status, documentType);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _stockDocumentService.GetDeliveryOrderByIdAsync(id);
            return Ok(result);
        }

        [HttpGet("status-count")]
        public async Task<IActionResult> GetStatusCount([FromQuery] string? documentType)
        {
            var result = await _stockDocumentService.GetStatusCountAsync(documentType);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDeliveryOrderDto dto)
        {
            var result = await _stockDocumentService.CreateDeliveryOrderAsync(dto);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDeliveryOrderDto dto)
        {
            var result = await _stockDocumentService.UpdateDeliveryOrderAsync(id, dto);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _stockDocumentService.DeleteDeliveryOrderAsync(id);
            return Ok("Delivery order deleted successfully.");
        }

        [HttpPost("{id:int}/items")]
        public async Task<IActionResult> AddItem(int id, [FromBody] DeliveryOrderItemUpsertDto dto)
        {
            var result = await _stockDocumentService.AddItemAsync(id, dto);
            return Ok(result);
        }

        [HttpPut("{id:int}/items/{itemId:int}")]
        public async Task<IActionResult> UpdateItem(int id, int itemId, [FromBody] DeliveryOrderItemUpsertDto dto)
        {
            var result = await _stockDocumentService.UpdateItemAsync(id, itemId, dto);
            return Ok(result);
        }

        [HttpDelete("{id:int}/items/{itemId:int}")]
        public async Task<IActionResult> DeleteItem(int id, int itemId)
        {
            var result = await _stockDocumentService.DeleteItemAsync(id, itemId);
            return Ok(result);
        }

        [HttpPost("{id:int}/mark-waiting")]
        public async Task<IActionResult> MarkWaiting(int id)
        {
            var result = await _stockDocumentService.MarkWaitingAsync(id);
            return Ok(result);
        }

        [HttpPost("{id:int}/mark-ready")]
        public async Task<IActionResult> MarkReady(int id)
        {
            var result = await _stockDocumentService.MarkReadyAsync(id);
            return Ok(result);
        }

        [HttpPost("{id:int}/confirm")]
        public async Task<IActionResult> Confirm(int id)
        {
            var result = await _stockDocumentService.ConfirmAsync(id);
            return Ok(result);
        }

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _stockDocumentService.CancelAsync(id);
            return Ok(result);
        }
    }
}
