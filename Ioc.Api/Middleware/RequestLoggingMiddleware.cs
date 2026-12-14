using System.Diagnostics;

namespace Ioc.Api.Middleware;

/// <summary>
/// Middleware ghi log mọi HTTP request/response (Method, Path, Query, StatusCode, ElapsedMs, CorrelationId)
/// và gắn header X-Elapsed-Ms vào response.
/// </summary>
public sealed class RequestLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestLoggingMiddleware> logger)
{
    private const string ElapsedHeaderName = "X-Elapsed-Ms";

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        // Gắn header thời gian xử lý ngay trước khi response bắt đầu ghi ra network
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[ElapsedHeaderName] = stopwatch.ElapsedMilliseconds.ToString();
            return Task.CompletedTask;
        });

        string method = context.Request.Method;
        string path = context.Request.Path.Value ?? "/";
        string query = context.Request.QueryString.HasValue ? context.Request.QueryString.Value! : string.Empty;
        string correlationId = context.TraceIdentifier;

        try
        {
            await next(context);
        }
        finally
        {
            stopwatch.Stop();
            int statusCode = context.Response.StatusCode;
            double elapsedMs = stopwatch.Elapsed.TotalMilliseconds;

            if (statusCode >= StatusCodes.Status500InternalServerError)
            {
                logger.LogError(
                    "[HTTP] {Method} {Path}{Query} -> {StatusCode} ({ElapsedMs:F2} ms) | CorrelationId: {CorrelationId}",
                    method, path, query, statusCode, elapsedMs, correlationId);
            }
            else if (statusCode >= StatusCodes.Status400BadRequest)
            {
                logger.LogWarning(
                    "[HTTP] {Method} {Path}{Query} -> {StatusCode} ({ElapsedMs:F2} ms) | CorrelationId: {CorrelationId}",
                    method, path, query, statusCode, elapsedMs, correlationId);
            }
            else
            {
                logger.LogInformation(
                    "[HTTP] {Method} {Path}{Query} -> {StatusCode} ({ElapsedMs:F2} ms) | CorrelationId: {CorrelationId}",
                    method, path, query, statusCode, elapsedMs, correlationId);
            }
        }
    }
}
