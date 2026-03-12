using Inventory.Application.DTOs;
using Inventory.Application.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;

namespace Inventory.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    [SwaggerTag("API quản lý chứng từ kho (Stock Documents)")]
    public class StockDocumentsController : ControllerBase
    {
        private readonly IStockDocumentService _stockDocumentService;

        public StockDocumentsController(IStockDocumentService stockDocumentService)
        {
            _stockDocumentService = stockDocumentService;
        }

        [HttpGet]
        [SwaggerOperation(
            Summary = "Lấy danh sách chứng từ kho",
            Description = "Hỗ trợ phân trang và lọc theo trạng thái (status), loại chứng từ (documentType).")]
        [ProducesResponseType(typeof(PagedResultDto<StockDocumentListItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? status,
            [FromQuery] string? documentType,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 5)
        {
            if (pageSize > 20)
            {
                pageSize = 20;
            }

            var result = await _stockDocumentService.GetStockDocumentsAsync(status, documentType, page, pageSize);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [SwaggerOperation(
            Summary = "Lấy chi tiết chứng từ kho theo ID",
            Description = "Trả về thông tin chi tiết chứng từ và danh sách các items bên trong.")]
        [ProducesResponseType(typeof(StockDocumentDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _stockDocumentService.GetStockDocumentByIdAsync(id);
            return Ok(result);
        }

        [HttpGet("status-count")]
        [SwaggerOperation(
            Summary = "Đếm số lượng chứng từ theo trạng thái",
            Description = "Trả về thống kê số lượng chứng từ Draft, Waiting, Ready, Done, Cancelled.")]
        [ProducesResponseType(typeof(StockDocumentStatusCountDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetStatusCount([FromQuery] string? documentType)
        {
            var result = await _stockDocumentService.GetStatusCountAsync(documentType);
            return Ok(result);
        }

        [HttpPut("{id:int}/location")]
        [SwaggerOperation(
            Summary = "Cập nhật vị trí xuất/nhập kho cho chứng từ",
            Description = "Cập nhật FromLocationId và ToLocationId cho chứng từ đang ở trạng thái Pending.")]
        [ProducesResponseType(typeof(StockDocumentDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateLocation(int id, [FromBody] UpdateStockDocumentLocationDto dto)
        {
            var result = await _stockDocumentService.UpdateLocationAsync(id, dto);
            return Ok(result);
        }
    }
}
