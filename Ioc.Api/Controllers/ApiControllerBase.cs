using Ioc.Api.Common;
using Microsoft.AspNetCore.Mvc;

namespace Ioc.Api.Controllers;

/// <summary>
/// Lớp Controller nền tảng dùng chung cho toàn bộ API.
/// Tự động bọc dữ liệu vào ApiResponse&lt;T&gt; và gắn TraceId từ HttpContext.
/// </summary>
[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected string TraceId => HttpContext.TraceIdentifier;

    protected ActionResult<ApiResponse<T>> OkResponse<T>(
        T? data,
        string message = "Thành công.") =>
        Ok(ApiResponse<T>.Ok(data, message, TraceId));

    protected ActionResult<ApiResponse<T>> CreatedResponse<T>(
        string actionName,
        object routeValues,
        T data,
        string message = "Tạo mới thành công.") =>
        CreatedAtAction(
            actionName,
            routeValues,
            ApiResponse<T>.Ok(data, message, TraceId));

    protected ActionResult<ApiResponse<T>> ErrorResponse<T>(
        int statusCode,
        string code,
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null) =>
        StatusCode(statusCode, ApiResponse<T>.Fail(code, message, errors, TraceId));
}
