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
                    nameof(GetReorderingRuleById),
                    new {id = result.Id },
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

        [HttpGet("{locationId}")]
        [SwaggerOperation(Summary = "Get reordering rule base on location")]
        public async Task<IActionResult> GetReorderingRuleById(int locationId)
        {
            try
            {
                var result = await _reorderingRuleService.GetReOrderingRuleByLocationIdAsync(locationId);
                return Ok(result);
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


        [HttpGet]
        [SwaggerOperation(Summary = "Get all reordering rule in db with pagination and filtering")]
        public async Task<IActionResult> GetReorderingRules([FromQuery] int page = 1, [FromQuery] int pageSize = 10,
            [FromQuery] bool? isActive = null, [FromQuery] string? search = null, [FromQuery] int? locationId = null)
        {
            try
            {
                var result = await _reorderingRuleService.GetPaginatedAsync(page, pageSize, isActive, search, locationId);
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


        [HttpDelete("{locationId}/{productId}")]
        [SwaggerOperation(Summary = "Soft delete reordering rule {location & product id required}")]
        public async Task<IActionResult> DeleteReorderingRule(int locationId, int productId)
        {
            try
            {
                var result = await _reorderingRuleService.DeleteReOrderingRuleAsync(locationId, productId);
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


        [HttpPost("{locationId}/{productId}/reactivate")]
        [SwaggerOperation(Summary = "reactive reordering rule {location & product id required}")]
        public async Task<IActionResult> ReactivateReorderingRule(int locationId, int productId)
        {
            try
            {
                var result = await _reorderingRuleService.ReActivateReOrderingRuleAsync(locationId, productId);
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

        [HttpPut("{locationId}/{productId}")]
        [SwaggerOperation(Summary = "Update reordering rule {location & product id required}")]
        public async Task<IActionResult> UpdateReorderingRule(int locationId, int productId, UpdateReorderingRuleRequest request)
        {
            var validation = new UpdateReorderingRuleValidation();
            var validationResult = await validation.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return StatusCode(422, new { Message = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)) });
            }

            try
            {
                var result = await _reorderingRuleService.UpdaReOrOrderingRuleAsync(request, locationId, productId);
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
