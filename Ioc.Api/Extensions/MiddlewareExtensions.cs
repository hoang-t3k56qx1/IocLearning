using Ioc.Api.Middleware;

namespace Ioc.Api.Extensions;

public static class MiddlewareExtensions
{
    /// <summary>
    /// Đăng ký các middleware theo đúng thứ tự HTTP Pipeline:
    /// 1. CorrelationIdMiddleware  (tạo/đọc X-Correlation-Id trước để mọi lỗi đều có TraceId)
    /// 2. RequestLoggingMiddleware (bọc ngoài ExceptionHandler để log được đúng status 500/422/404)
    /// 3. UseExceptionHandler      (bắt mọi exception từ Controller/Service/Repository qua GlobalExceptionHandler)
    /// </summary>
    public static IApplicationBuilder UseIocRequestPipeline(this IApplicationBuilder app)
    {
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseExceptionHandler();
        return app;
    }
}
