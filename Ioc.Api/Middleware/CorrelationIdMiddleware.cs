namespace Ioc.Api.Middleware;

/// <summary>
/// Middleware gắn mã truy vết X-Correlation-Id cho mọi HTTP request.
/// Nếu client (Flutter/Postman/Gateway) gửi sẵn header X-Correlation-Id thì tái sử dụng,
/// ngược lại server tự sinh mới và đồng bộ vào HttpContext.TraceIdentifier.
/// </summary>
public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        string correlationId = context.Request.Headers.TryGetValue(HeaderName, out var incoming)
            && !string.IsNullOrWhiteSpace(incoming)
                ? incoming.ToString().Trim()
                : Guid.NewGuid().ToString("N");

        // Đồng bộ vào TraceIdentifier để ApiResponse<T>.TraceId và log dùng chung 1 mã
        context.TraceIdentifier = correlationId;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        await next(context);
    }
}
