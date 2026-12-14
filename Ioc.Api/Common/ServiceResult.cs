namespace Ioc.Api.Common;

/// <summary>
/// Kết quả trả về từ tầng Service lên Controller (Result Pattern).
/// Tầng Service KHÔNG phụ thuộc vào Controller/ActionResult mà chỉ trả kết quả nghiệp vụ thuần.
/// </summary>
public sealed record ServiceResult<T>(
    bool IsSuccess,
    int StatusCode,
    string Code,
    string Message,
    T? Data = default,
    IReadOnlyDictionary<string, string[]>? Errors = null)
{
    public static ServiceResult<T> Ok(T? data, string message = "Thành công.") =>
        new(true, StatusCodes.Status200OK, ApiErrorCodes.Success, message, data);

    public static ServiceResult<T> Created(T data, string message = "Tạo mới thành công.") =>
        new(true, StatusCodes.Status201Created, ApiErrorCodes.Success, message, data);

    public static ServiceResult<T> Fail(
        int statusCode,
        string code,
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null) =>
        new(false, statusCode, code, message, default, errors);

    public static ServiceResult<T> ValidationFail(IReadOnlyDictionary<string, string[]> errors)
    {
        string firstError = errors
            .SelectMany(kv => kv.Value)
            .FirstOrDefault(msg => !string.IsNullOrWhiteSpace(msg))
            ?? "Dữ liệu đầu vào không hợp lệ.";

        return new(
            false,
            StatusCodes.Status400BadRequest,
            ApiErrorCodes.ValidationError,
            firstError,
            default,
            errors);
    }
}
