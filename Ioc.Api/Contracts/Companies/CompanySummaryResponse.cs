namespace Ioc.Api.Contracts.Companies;

/// <summary>
/// Response DTO gọn nhẹ dành cho danh sách doanh nghiệp.
/// </summary>
public sealed record CompanySummaryResponse(
    Guid Id,
    string Name,
    string TaxCode,
    string Address,
    decimal CharterCapital,
    DateOnly EstablishedDate,
    bool IsActive,
    IReadOnlyList<string> Industries,
    int EmployeeCount);
