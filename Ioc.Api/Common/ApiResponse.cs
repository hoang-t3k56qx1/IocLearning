namespace Ioc.Api.Common;

/// <summary>
/// Chuẩn cấu trúc response thống nhất cho toàn bộ IOC/ERP API:
/// luôn có success, code, message, data, errors và traceId.
/// </summary>
public sealed record ApiResponse<T>(
    bool Success,
    string Code,
    string Message,
    T? Data = default,
    IReadOnlyDictionary<string, string[]>? Errors = null,
    string? TraceId = null)
{
    public static ApiResponse<T> Ok(
        T? data,
        string message = "Thành công.",
        string? traceId = null) =>
        new(
            Success: true,
            Code: ApiErrorCodes.Success,
            Message: message,
            Data: data,
            Errors: null,
            TraceId: traceId);

    public static ApiResponse<T> Fail(
        string code,
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null,
        string? traceId = null) =>
        new(
            Success: false,
            Code: code,
            Message: message,
            Data: default,
            Errors: errors,
            TraceId: traceId);

    public static ApiResponse<T> ValidationFail(
        IReadOnlyDictionary<string, string[]> errors,
        string? fallbackMessage = null,
        string? traceId = null)
    {
        // Lấy câu lỗi đầu tiên làm message để client hiển thị ngay (Toast/Dialog)
        // mà vẫn giữ đầy đủ errors theo từng field cho form highlight.
        string firstError = errors
            .SelectMany(kv => kv.Value)
            .FirstOrDefault(msg => !string.IsNullOrWhiteSpace(msg))
            ?? fallbackMessage
            ?? "Dữ liệu đầu vào không hợp lệ.";

        return new ApiResponse<T>(
            Success: false,
            Code: ApiErrorCodes.ValidationError,
            Message: firstError,
            Data: default,
            Errors: errors,
            TraceId: traceId);
    }
}
