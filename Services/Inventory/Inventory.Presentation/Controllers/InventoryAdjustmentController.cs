using Inventory.Application.DTOs;
using Inventory.Application.DTOs.PurchaseOrder;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryAdjustmentController : ControllerBase
    {
        private readonly IInventoryVoucherService _voucherService;

        public InventoryAdjustmentController(IInventoryVoucherService voucherService)
        {
            _voucherService = voucherService;
        }

        [HttpPost("create-voucher")]
        public async Task<IActionResult> CreateVoucher([FromBody] int currentInventoryId)
        { 
            if (currentInventoryId <= 0)
                return BadRequest("Invalid inventory id");

            try
            {
                var transaction = await _voucherService.CreateInventoryVoucher(currentInventoryId);

                var dto = new StockTransactionResponse
                {
                    Id = transaction.Id,
                    ProductId = transaction.ProductId ?? 0,
                    PlannedQty = transaction.PlannedQty ?? 0,
                    ActualQty = transaction.ActualQty,
                };

                return Ok(dto); 
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }


        [HttpPost("complete")]
        public async Task<IActionResult> Complete([FromBody] CompleteAdjustmentRequest request)
        {
            if (request == null)
                return BadRequest("Invalid request");

            try
            {
                var transaction = await _voucherService.CompleteInventoryVoucher(
                    request.TransactionId,
                    request.Quantity,
                    request.Origin
                );
                return Ok(transaction); 
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
