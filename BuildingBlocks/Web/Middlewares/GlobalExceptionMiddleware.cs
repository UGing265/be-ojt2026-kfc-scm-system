using BuildingBlocks.Exceptions;
using BuildingBlocks.Web.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace BuildingBlocks.Web.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var statusCode = (int)HttpStatusCode.InternalServerError;
            string message = "Lỗi hệ thống (Internal Server Error). Vui lòng thử lại sau.";
            Dictionary<string, string[]>? errors = null;

            if (exception is CustomException customEx)
            {
                statusCode = (int)customEx.StatusCode;
                message = customEx.Message;
                errors = customEx.Errors;
            }
            else if (exception is NotImplementedException)
            {
                statusCode = (int)HttpStatusCode.NotImplemented;
                message = "Chức năng chưa được hỗ trợ (Not Implemented).";
            }
            else if (exception.Message.Contains("EnableRetryOnFailure") || 
                     exception.Message.Contains("establishing a connection to SQL Server") || 
                     exception.Message.Contains("network-related"))
            {
                statusCode = (int)HttpStatusCode.InternalServerError;
                message = "Không thể kết nối đến máy chủ Cơ sở dữ liệu. Vui lòng kiểm tra lại đường truyền hoặc trạng thái Database Server.";
            }
            else
            {
                // Optionally append real exception message in non-prod environments.
                // For a robust system, we hide stack trace / native messages in prod.
                message = exception.Message;
            }

            var response = ApiResponse<object>.Failure(statusCode, message, errors);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var json = JsonSerializer.Serialize(response, options);

            await context.Response.WriteAsync(json);
        }
    }
}
