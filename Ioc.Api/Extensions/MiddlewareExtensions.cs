using Ioc.Api.Middleware;

namespace Ioc.Api.Extensions;

public static class MiddlewareExtensions
{
    /// <summary>
    /// Đăng ký các custom middleware theo đúng thứ tự HTTP Pipeline:
    /// 1. CorrelationIdMiddleware (tạo/đọc X-Correlation-Id trước)
    /// 2. RequestLoggingMiddleware (đo thời gian &amp; log kèm CorrelationId)
    /// </summary>
    public static IApplicationBuilder UseIocRequestPipeline(this IApplicationBuilder app)
    {
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseMiddleware<RequestLoggingMiddleware>();
        return app;
    }
}
