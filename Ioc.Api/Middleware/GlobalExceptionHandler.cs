using System.Text.Json;
using Ioc.Api.Common;
using Ioc.Api.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace Ioc.Api.Middleware;

/// <summary>
/// Global Exception Handler chuẩn hiện đại (.NET 8-10) triển khai IExceptionHandler.
/// Bắt mọi exception chưa được xử lý trong HTTP pipeline, ghi log chuẩn trên server
/// và luôn trả về đúng cấu trúc ApiResponse&lt;object&gt; (không bao giờ lộ stack trace ở Production).
/// </summary>
public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        string traceId = httpContext.TraceIdentifier;

        (int statusCode, string code, string message, IReadOnlyDictionary<string, string[]>? errors) =
            MapException(httpContext, exception);

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "Unhandled exception occurred | TraceId: {TraceId} | Path: {Path}",
                traceId,
                httpContext.Request.Path);
        }
        else if (statusCode == 499)
        {
            logger.LogInformation(
                "Request cancelled by client | TraceId: {TraceId} | Path: {Path}",
                traceId,
                httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning(
                "Handled application exception ({Code}): {Message} | TraceId: {TraceId}",
                code,
                message,
                traceId);
        }

        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/json; charset=utf-8";

        var response = ApiResponse<object>.Fail(
            code: code,
            message: message,
            errors: errors,
            traceId: traceId);

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        // Trả về true báo cho ASP.NET Core biết exception đã được xử lý xong
        return true;
    }

    private (int StatusCode, string Code, string Message, IReadOnlyDictionary<string, string[]>? Errors)
        MapException(HttpContext httpContext, Exception exception)
    {
        switch (exception)
        {
            case AppException appEx:
                return (appEx.StatusCode, appEx.ErrorCode, appEx.Message, null);

            case OperationCanceledException when httpContext.RequestAborted.IsCancellationRequested:
                return (499, "REQUEST_CANCELLED", "Yêu cầu đã bị hủy bởi client.", null);

            case BadHttpRequestException or JsonException:
                return (
                    StatusCodes.Status400BadRequest,
                    ApiErrorCodes.BadRequest,
                    "Yêu cầu HTTP hoặc nội dung JSON không hợp lệ.",
                    null);

            default:
                // Production tuyệt đối ẩn chi tiết kỹ thuật; Development chỉ hiện thêm tên/message lỗi để debug nhanh
                IReadOnlyDictionary<string, string[]>? devErrors = environment.IsDevelopment()
                    ? new Dictionary<string, string[]>
                    {
                        ["debug"] = [$"{exception.GetType().Name}: {exception.Message}"]
                    }
                    : null;

                return (
                    StatusCodes.Status500InternalServerError,
                    ApiErrorCodes.InternalServerError,
                    "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau hoặc gửi mã TraceId cho bộ phận kỹ thuật.",
                    devErrors);
        }
    }
}
