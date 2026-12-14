namespace Ioc.Api.Models;

/// <summary>
/// Domain entity nội bộ đại diện cho Doanh nghiệp trong IOC/ERP.
/// Entity này KHÔNG BAO GIỜ được trả trực tiếp ra API vì chứa thông tin nội bộ
/// (ví dụ InternalAuditNote) và có thể thay đổi cấu trúc khi gắn Database ở Phase 03.
/// </summary>
public sealed class CompanyEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string TaxCode { get; init; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal CharterCapital { get; set; }
    public DateOnly EstablishedDate { get; init; }
    public string? Website { get; set; }
    public DateTime? LastInspectionAt { get; set; }
    public bool IsActive { get; set; } = true;
    public List<string> Industries { get; set; } = [];
    public int EmployeeCount { get; set; }
    public int ActiveEmployeeCount { get; set; }
    public decimal TotalMonthlyPayroll { get; set; }
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    // Trường nội bộ chỉ dành cho hệ thống/thanh tra — tuyệt đối không map ra Response DTO
    public string? InternalAuditNote { get; set; }
}
