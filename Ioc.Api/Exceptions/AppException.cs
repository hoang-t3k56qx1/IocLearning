using Ioc.Api.Common;

namespace Ioc.Api.Exceptions;

/// <summary>
/// Lớp Exception nền tảng cho toàn bộ lỗi có chủ đích trong IOC/ERP.
/// Khi bị ném ra ở bất kỳ tầng nào, GlobalExceptionHandler sẽ tự động bắt
/// và trả về đúng HTTP StatusCode + ErrorCode + Message theo chuẩn ApiResponse.
/// </summary>
public abstract class AppException(int statusCode, string errorCode, string message)
    : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string ErrorCode { get; } = errorCode;
}

public sealed class NotFoundException(
    string message,
    string errorCode = ApiErrorCodes.CompanyNotFound)
    : AppException(StatusCodes.Status404NotFound, errorCode, message);

public sealed class ConflictException(
    string message,
    string errorCode = ApiErrorCodes.TaxCodeAlreadyExists)
    : AppException(StatusCodes.Status409Conflict, errorCode, message);

public sealed class BusinessRuleException(
    string message,
    string errorCode = ApiErrorCodes.CompanyInactive)
    : AppException(StatusCodes.Status422UnprocessableEntity, errorCode, message);
