using Inventory.Application.DTOs.ReorderingRule;
using Inventory.Application.IServices;
using Inventory.Application.Validations.ReorderingRule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Inventory.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReorderingRuleController : ControllerBase
    {
        private readonly IReorderingRuleService _reorderingRuleService;

        public ReorderingRuleController(
            IReorderingRuleService reorderingRuleService)
        {
            _reorderingRuleService = reorderingRuleService;
        }


        [HttpPost]
        [SwaggerOperation(Summary = "Create new reordering rule")]
        public async Task<IActionResult> CreateReorderingRule([FromBody] CreateReorderingRuleRequest request)
        {
            var validation = new CreateReorderingRuleValidation();
            var validationResult = await validation.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return StatusCode(422, new { Message = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)) });
            }

            try
            {
                var result = await _reorderingRuleService.CreateReOrderingRuleAsync(request);
                return CreatedAtAction(
                    nameof(GetReorderingRules),
                    new { },
                    result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }




        [HttpGet]
        [SwaggerOperation(Summary = "Get all reordering rule in db with pagination and filtering")]
        public async Task<IActionResult> GetReorderingRules([FromQuery] int page = 1, [FromQuery] int pageSize = 10,
            [FromQuery] bool? isActive = null, [FromQuery] string? search = null, [FromQuery] int? productWarehouseId = null)
        {
            try
            {
                var result = await _reorderingRuleService.GetPaginatedAsync(page, pageSize, isActive, search, productWarehouseId);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }


        [HttpDelete("{productWarehouseId}")]
        [SwaggerOperation(Summary = "Soft delete reordering rule {productWarehouseId required}")]
        public async Task<IActionResult> DeleteReorderingRule(int productWarehouseId)
        {
            try
            {
                var result = await _reorderingRuleService.DeleteReOrderingRuleAsync(productWarehouseId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }


        [HttpPost("{productWarehouseId}/reactivate")]
        [SwaggerOperation(Summary = "reactive reordering rule {productWarehouseId required}")]
        public async Task<IActionResult> ReactivateReorderingRule(int productWarehouseId)
        {
            try
            {
                var result = await _reorderingRuleService.ReActivateReOrderingRuleAsync(productWarehouseId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPut("{productWarehouseId}")]
        [SwaggerOperation(Summary = "Update reordering rule {productWarehouseId required}")]
        public async Task<IActionResult> UpdateReorderingRule(int productWarehouseId, UpdateReorderingRuleRequest request)
        {
            var validation = new UpdateReorderingRuleValidation();
            var validationResult = await validation.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return StatusCode(422, new { Message = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)) });
            }

            try
            {
                var result = await _reorderingRuleService.UpdaReOrOrderingRuleAsync(request, productWarehouseId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }



    }
}
