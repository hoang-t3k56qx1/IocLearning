namespace Ioc.Api.Contracts.Companies;

/// <summary>
/// Response DTO đầy đủ cho màn hình chi tiết (vẫn ẩn các trường nội bộ như InternalAuditNote).
/// </summary>
public sealed record CompanyDetailResponse(
    Guid Id,
    string Name,
    string TaxCode,
    string Address,
    decimal CharterCapital,
    DateOnly EstablishedDate,
    string? Website,
    DateTime? LastInspectionAt,
    bool IsActive,
    IReadOnlyList<string> Industries,
    int EmployeeCount,
    int ActiveEmployeeCount,
    decimal TotalMonthlyPayroll,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
