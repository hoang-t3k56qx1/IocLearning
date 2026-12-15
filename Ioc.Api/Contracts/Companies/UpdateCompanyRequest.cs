using System.ComponentModel.DataAnnotations;

namespace Ioc.Api.Contracts.Companies;

/// <summary>
/// DTO cập nhật doanh nghiệp: cố tình KHÔNG chứa TaxCode và EstablishedDate
/// vì đây là thông tin pháp lý cố định, chống lỗi Over-Posting (Mass Assignment).
/// </summary>
public sealed record UpdateCompanyRequest : IValidatableObject
{
    [Required(ErrorMessage = "Tên doanh nghiệp không được để trống.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Tên doanh nghiệp phải từ 2 đến 200 ký tự.")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Địa chỉ doanh nghiệp không được để trống.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Địa chỉ doanh nghiệp phải từ 5 đến 300 ký tự.")]
    public string Address { get; init; } = string.Empty;

    [Range(typeof(decimal), "1", "1000000000000000", ErrorMessage = "Vốn điều lệ phải lớn hơn 0.")]
    public decimal CharterCapital { get; init; }

    [Url(ErrorMessage = "Địa chỉ website không đúng định dạng URL (VD: https://example.vn).")]
    [StringLength(255, ErrorMessage = "Địa chỉ website tối đa 255 ký tự.")]
    public string? Website { get; init; }

    public IReadOnlyList<string>? Industries { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Industries is not null)
        {
            if (Industries.Count > 10)
            {
                yield return new ValidationResult(
                    "Mỗi doanh nghiệp chỉ được khai báo tối đa 10 ngành nghề.",
                    [nameof(Industries)]);
            }

            if (Industries.Any(i => string.IsNullOrWhiteSpace(i) || i.Trim().Length > 80))
            {
                yield return new ValidationResult(
                    "Mỗi ngành nghề không được để trống và tối đa 80 ký tự.",
                    [nameof(Industries)]);
            }
        }
    }
}
