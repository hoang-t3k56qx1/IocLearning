using System.ComponentModel.DataAnnotations;
using Ioc.Api.Validation;

namespace Ioc.Api.Contracts.Companies;

public sealed record CreateCompanyRequest : IValidatableObject
{
    [Required(ErrorMessage = "Tên doanh nghiệp không được để trống.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Tên doanh nghiệp phải từ 2 đến 200 ký tự.")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Mã số thuế không được để trống.")]
    [RegularExpression(@"^\d{10}(-\d{3})?$", ErrorMessage = "Mã số thuế phải gồm 10 chữ số hoặc dạng 10 chữ số-3 chữ số (VD: 0101234567 hoặc 0101234567-001).")]
    public string TaxCode { get; init; } = string.Empty;

    [Required(ErrorMessage = "Địa chỉ doanh nghiệp không được để trống.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Địa chỉ doanh nghiệp phải từ 5 đến 300 ký tự.")]
    public string Address { get; init; } = string.Empty;

    [Range(typeof(decimal), "1", "1000000000000000", ErrorMessage = "Vốn điều lệ phải lớn hơn 0.")]
    public decimal CharterCapital { get; init; }

    [NotInFutureDate(minYear: 1900, ErrorMessage = "Ngày thành lập không được nằm ở tương lai.")]
    public DateOnly EstablishedDate { get; init; }

    [Url(ErrorMessage = "Địa chỉ website không đúng định dạng URL (VD: https://example.vn).")]
    [StringLength(255, ErrorMessage = "Địa chỉ website tối đa 255 ký tự.")]
    public string? Website { get; init; }

    public IReadOnlyList<string>? Industries { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EstablishedDate == default)
        {
            yield return new ValidationResult(
                "Ngày thành lập là bắt buộc (định dạng YYYY-MM-DD).",
                [nameof(EstablishedDate)]);
        }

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
