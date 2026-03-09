using Inventory.Application.DTOs;
using Inventory.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Inventory.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    [SwaggerTag("API quản lý Phiếu xuất/chuyển kho (Delivery/Transfer Orders)")]
    public class DeliveryOrdersController : ControllerBase
    {
        private readonly IStockDocumentService _stockDocumentService;

        public DeliveryOrdersController(IStockDocumentService stockDocumentService)
        {
            _stockDocumentService = stockDocumentService;
        }

        [HttpGet]
        [SwaggerOperation(
            Summary = "Lấy danh sách phiếu",
            Description = "Hỗ trợ phân trang và lọc theo trạng thái (status), loại phiếu (documentType).")]
        [ProducesResponseType(typeof(PagedResultDto<DeliveryOrderListItemDto>), StatusCodes.Status200OK)]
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

            var result = await _stockDocumentService.GetDeliveryOrdersAsync(status, documentType, page, pageSize);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [SwaggerOperation(
            Summary = "Lấy chi tiết phiếu theo ID",
            Description = "Trả về thông tin chi tiết phiếu và danh sách các sản phẩm (items) bên trong.")]
        [ProducesResponseType(typeof(DeliveryOrderDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _stockDocumentService.GetDeliveryOrderByIdAsync(id);
            return Ok(result);
        }

        [HttpGet("status-count")]
        [SwaggerOperation(
            Summary = "Đếm số lượng phiếu theo trạng thái",
            Description = "Trả về thống kê số lượng phiếu Nháp (Draft), Chờ (Waiting), Sẵn sàng (Ready), Hoàn thành (Done), Đã hủy (Cancelled).")]
        [ProducesResponseType(typeof(DeliveryOrderStatusCountDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetStatusCount([FromQuery] string? documentType)
        {
            var result = await _stockDocumentService.GetStatusCountAsync(documentType);
            return Ok(result);
        }

        [HttpPost]
        [SwaggerOperation(
            Summary = "Tạo mới phiếu xuất/chuyển kho",
            Description = "Khởi tạo phiếu cùng danh sách sản phẩm. Trạng thái mặc định là Draft.")]
        [ProducesResponseType(typeof(DeliveryOrderDetailDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create([FromBody] CreateDeliveryOrderDto dto)
        {
            var result = await _stockDocumentService.CreateDeliveryOrderAsync(dto);
            return StatusCode(201, result);
        }

        [HttpPut("{id:int}")]
        [SwaggerOperation(
            Summary = "Cập nhật thông tin Header phiếu",
            Description = "Cập nhật các thông tin chung của phiếu (chỉ áp dụng khi phiếu chưa Done/Cancelled).")]
        [ProducesResponseType(typeof(DeliveryOrderDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDeliveryOrderDto dto)
        {
            var result = await _stockDocumentService.UpdateDeliveryOrderAsync(id, dto);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        [SwaggerOperation(
            Summary = "Xóa phiếu",
            Description = "Xóa hoàn toàn phiếu khỏi hệ thống (chỉ áp dụng khi phiếu ở trạng thái cho phép).")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Delete(int id)
        {
            await _stockDocumentService.DeleteDeliveryOrderAsync(id);
            return Ok(new { message = "Delivery order deleted successfully." }); // Using object wrapper similar to Products
        }

        [HttpPost("{id:int}/items")]
        [SwaggerOperation(
            Summary = "Thêm sản phẩm vào phiếu",
            Description = "Thêm một dòng chi tiết sản phẩm mới vào phiếu đã tồn tại.")]
        [ProducesResponseType(typeof(DeliveryOrderDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AddItem(int id, [FromBody] DeliveryOrderItemUpsertDto dto)
        {
            var result = await _stockDocumentService.AddItemAsync(id, dto);
            return Ok(result);
        }

        [HttpPut("{id:int}/items/{itemId:int}")]
        [SwaggerOperation(
            Summary = "Cập nhật dòng sản phẩm trong phiếu",
            Description = "Chỉnh sửa số lượng, đơn vị, lô... của một dòng sản phẩm cụ thể.")]
        [ProducesResponseType(typeof(DeliveryOrderDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateItem(int id, int itemId, [FromBody] DeliveryOrderItemUpsertDto dto)
        {
            var result = await _stockDocumentService.UpdateItemAsync(id, itemId, dto);
            return Ok(result);
        }

        [HttpDelete("{id:int}/items/{itemId:int}")]
        [SwaggerOperation(
            Summary = "Xóa dòng sản phẩm khỏi phiếu",
            Description = "Xóa một sản phẩm cụ thể khỏi danh sách của phiếu.")]
        [ProducesResponseType(typeof(DeliveryOrderDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteItem(int id, int itemId)
        {
            var result = await _stockDocumentService.DeleteItemAsync(id, itemId);
            return Ok(result);
        }

        [HttpPost("{id:int}/mark-waiting")]
        [SwaggerOperation(
            Summary = "Chuyển phiếu sang trạng thái Waiting",
            Description = "Đẩy phiếu từ Draft sang Waiting (chờ chuẩn bị / lấy hàng).")]
        [ProducesResponseType(typeof(DeliveryOrderDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> MarkWaiting(int id)
        {
            var result = await _stockDocumentService.MarkWaitingAsync(id);
            return Ok(result);
        }

        [HttpPost("{id:int}/mark-ready")]
        [SwaggerOperation(
            Summary = "Chuyển phiếu sang trạng thái Ready (Reserve hàng)",
            Description = "Hệ thống kiểm tra tồn kho. Nếu đủ sẽ tạo reserve và chuyển phiếu sang Ready.")]
        [ProducesResponseType(typeof(DeliveryOrderDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> MarkReady(int id)
        {
            var result = await _stockDocumentService.MarkReadyAsync(id);
            return Ok(result);
        }

        [HttpPost("{id:int}/confirm")]
        [SwaggerOperation(
            Summary = "Chốt phiếu xuất (Confirm/Done)",
            Description = "Xác nhận xuất kho thực tế, trừ tồn kho và hoàn tất phiếu.")]
        [ProducesResponseType(typeof(DeliveryOrderDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Confirm(int id)
        {
            var result = await _stockDocumentService.ConfirmAsync(id);
            return Ok(result);
        }

        [HttpPost("{id:int}/cancel")]
        [SwaggerOperation(
            Summary = "Hủy phiếu (Cancel)",
            Description = "Hủy bỏ phiếu. Nếu hàng đã bị reserve (Ready) thì hệ thống tự động release trả lại tồn kho.")]
        [ProducesResponseType(typeof(DeliveryOrderDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _stockDocumentService.CancelAsync(id);
            return Ok(result);
        }
    }
}
