namespace Ioc.Api.Common;

/// <summary>
/// Bảng mã kết quả/mã lỗi cố định (UPPER_SNAKE_CASE) để client xử lý logic chính xác
/// mà không phụ thuộc vào chuỗi mô tả message.
/// </summary>
public static class ApiErrorCodes
{
    public const string Success = "SUCCESS";
    public const string ValidationError = "VALIDATION_ERROR";
    public const string BadRequest = "BAD_REQUEST";
    public const string Unauthorized = "UNAUTHORIZED";
    public const string Forbidden = "FORBIDDEN";
    public const string CompanyNotFound = "COMPANY_NOT_FOUND";
    public const string TaxCodeAlreadyExists = "TAX_CODE_ALREADY_EXISTS";
    public const string CompanyInactive = "COMPANY_INACTIVE";
    public const string InternalServerError = "INTERNAL_SERVER_ERROR";
}
