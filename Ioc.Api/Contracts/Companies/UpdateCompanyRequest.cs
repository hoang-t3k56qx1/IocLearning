namespace Ioc.Api.Contracts.Companies;

/// <summary>
/// DTO cập nhật doanh nghiệp: cố tình KHÔNG chứa TaxCode và EstablishedDate
/// vì đây là thông tin pháp lý cố định, chống lỗi Over-Posting (Mass Assignment).
/// </summary>
public sealed record UpdateCompanyRequest(
    string Name,
    string Address,
    decimal CharterCapital,
    string? Website = null,
    IReadOnlyList<string>? Industries = null);
