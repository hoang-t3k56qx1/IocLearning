using System.ComponentModel.DataAnnotations;

namespace Ioc.Api.Validation;

/// <summary>
/// Custom ValidationAttribute tái sử dụng được cho mọi trường DateOnly:
/// đảm bảo ngày nhập vào nằm từ minYear trở đi và không vượt quá ngày hiện tại.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class NotInFutureDateAttribute(int minYear = 1900) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success;

        if (value is not DateOnly date)
            return new ValidationResult("Định dạng ngày không hợp lệ.");

        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (date > today)
        {
            return new ValidationResult(
                ErrorMessage ?? $"Ngày không được lớn hơn ngày hiện tại ({today:yyyy-MM-dd}).");
        }

        if (date.Year < minYear)
        {
            return new ValidationResult(
                $"Năm phải từ {minYear} trở đi.");
        }

        return ValidationResult.Success;
    }
}
