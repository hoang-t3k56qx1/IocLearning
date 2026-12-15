using System.ComponentModel.DataAnnotations;

namespace Ioc.Api.Contracts.Companies;

/// <summary>
/// Query Parameters chuẩn cho API danh sách:
/// Searching (keyword), Filtering (industry, minCapital, maxCapital, onlyActive),
/// Sorting (sortBy, sortDir với whitelist an toàn), Pagination (page, pageSize).
/// </summary>
public sealed class CompanyQueryRequest : IValidatableObject
{
    public static readonly HashSet<string> AllowedSortFields = new(StringComparer.OrdinalIgnoreCase)
    {
        "name",
        "charterCapital",
        "establishedDate",
        "createdAtUtc",
        "employeeCount"
    };

    [StringLength(100, ErrorMessage = "Từ khóa tìm kiếm tối đa 100 ký tự.")]
    public string? Keyword { get; init; }

    [StringLength(80, ErrorMessage = "Tên ngành nghề lọc tối đa 80 ký tự.")]
    public string? Industry { get; init; }

    [Range(typeof(decimal), "0", "1000000000000000", ErrorMessage = "Vốn điều lệ tối thiểu không được âm.")]
    public decimal? MinCapital { get; init; }

    [Range(typeof(decimal), "0", "1000000000000000", ErrorMessage = "Vốn điều lệ tối đa không được âm.")]
    public decimal? MaxCapital { get; init; }

    public bool OnlyActive { get; init; }

    public string SortBy { get; init; } = "name";

    public string SortDir { get; init; } = "asc";

    [Range(1, int.MaxValue, ErrorMessage = "Số trang (page) phải từ 1 trở lên.")]
    public int Page { get; init; } = 1;

    [Range(1, 100, ErrorMessage = "Kích thước trang (pageSize) phải nằm trong khoảng từ 1 đến 100.")]
    public int? PageSize { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinCapital.HasValue && MaxCapital.HasValue && MinCapital > MaxCapital)
        {
            yield return new ValidationResult(
                "Vốn điều lệ tối thiểu (minCapital) không được lớn hơn vốn điều lệ tối đa (maxCapital).",
                [nameof(MinCapital), nameof(MaxCapital)]);
        }

        if (!string.IsNullOrWhiteSpace(SortBy) && !AllowedSortFields.Contains(SortBy.Trim()))
        {
            yield return new ValidationResult(
                $"Trường sắp xếp '{SortBy}' không được hỗ trợ. Chỉ chấp nhận: {string.Join(", ", AllowedSortFields)}.",
                [nameof(SortBy)]);
        }

        string dir = SortDir?.Trim() ?? "asc";
        if (!string.Equals(dir, "asc", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase))
        {
            yield return new ValidationResult(
                "Hướng sắp xếp (sortDir) chỉ chấp nhận 'asc' hoặc 'desc'.",
                [nameof(SortDir)]);
        }
    }
}
