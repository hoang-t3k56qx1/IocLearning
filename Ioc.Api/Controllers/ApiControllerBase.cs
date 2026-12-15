using Ioc.Api.Common;
using Microsoft.AspNetCore.Mvc;

namespace Ioc.Api.Controllers;

/// <summary>
/// Lớp Controller nền tảng dùng chung cho toàn bộ API.
/// Tự động bọc dữ liệu vào ApiResponse&lt;T&gt;, gắn TraceId và chuyển đổi ServiceResult&lt;T&gt; sang ActionResult.
/// </summary>
[ApiController]
[Produces("application/json")]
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

    protected ActionResult<ApiResponse<T>> FromServiceResult<T>(ServiceResult<T> result)
    {
        if (result.IsSuccess)
        {
            return StatusCode(
                result.StatusCode,
                ApiResponse<T>.Ok(result.Data, result.Message, TraceId));
        }

        return StatusCode(
            result.StatusCode,
            ApiResponse<T>.Fail(result.Code, result.Message, result.Errors, TraceId));
    }
}
