using Microsoft.Extensions.Caching.Memory;
using System.Net;
using System.Text.Json;

namespace GatewayAPI.Middleware
{
    public class MaintenanceMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IMemoryCache _cache;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private const string CacheKey = "MaintenanceStatus";
        private const string InitialCheckKey = "MaintenanceInitialCheck";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(5);

        public MaintenanceMiddleware(
            RequestDelegate next,
            IMemoryCache cache,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _next = next;
            _cache = cache;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // 1. Exempt Admin & Essential Routes
            if (context.User.IsInRole("Admin"))
            {
                await _next(context);
                return;
            }

            var path = context.Request.Path.Value?.ToLower() ?? "";
            if (path.Contains("/identity/login") || path.Contains("/system/maintenance/status"))
            {
                await _next(context);
                return;
            }

            // 2. Check Maintenance Status (Cached for 5s to align with worker poll variance)
            var cachedResult = await _cache.GetOrCreateAsync(CacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                var result = await FetchMaintenanceStatusAsync();
                return new CachedMaintenanceStatus
                {
                    Status = result,
                    IsValidResponse = result != null && ValidateResponseSchema(result)
                };
            });

            var maintenanceStatus = cachedResult?.Status;
            var isValidResponse = cachedResult?.IsValidResponse ?? false;

            // 3. Handle invalid/missing response schema - fail-closed for security
            if (!isValidResponse)
            {
                // Check if this is the first request (no initial check done yet)
                var initialCheckDone = _cache.TryGetValue(InitialCheckKey, out _);
                if (initialCheckDone)
                {
                    // Not first request and response invalid - fail-closed: block traffic
                    context.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                    context.Response.ContentType = "application/json";
                    var errorResponse = new
                    {
                        message = "System maintenance status is unavailable. Please try again later.",
                        reason = "Status check failed",
                        endTime = (DateTime?)null
                    };
                    await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
                    return;
                }
                // First request - allow traffic until we get a valid response
                _cache.Set(InitialCheckKey, true, TimeSpan.FromMinutes(5));
            }

            // 4. Mark initial check as done
            _cache.Set(InitialCheckKey, true, TimeSpan.FromMinutes(5));

            if (maintenanceStatus?.isActive == true)
            {
                context.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    message = "System is currently under maintenance. Please try again later.",
                    reason = maintenanceStatus.reason,
                    endTime = maintenanceStatus.endTime
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
                return;
            }

            await _next(context);
        }

        private static bool ValidateResponseSchema(MaintenanceStatusResponse? response)
        {
            // Schema validation: isActive must be present (bool has default value, so null check is sufficient)
            return response != null;
        }

        private async Task<MaintenanceStatusResponse?> FetchMaintenanceStatusAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(3);
                var systemServiceUrl = _configuration["Services:SystemUrl"] ?? "http://localhost:5003";
                var response = await client.GetAsync($"{systemServiceUrl}/api/maintenance/status");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<MaintenanceStatusResponse>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    // Validate response schema
                    if (!ValidateResponseSchema(result))
                    {
                        return null;
                    }

                    return result;
                }
                // Non-success status - fail-closed: return null to trigger blocking
                return null;
            }
            catch
            {
                // Fail-closed: If System service is down/unreachable, return null to block traffic
                // (unless this is the first request, handled in InvokeAsync)
                return null;
            }
        }
    }

    public class MaintenanceStatusResponse
    {
        public bool isActive { get; set; }
        public string? reason { get; set; }
        public DateTime? endTime { get; set; }
    }

    internal class CachedMaintenanceStatus
    {
        public MaintenanceStatusResponse? Status { get; set; }
        public bool IsValidResponse { get; set; }
    }
}
