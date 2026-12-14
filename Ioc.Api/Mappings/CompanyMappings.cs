using Ioc.Api.Contracts.Companies;
using Ioc.Api.Models;

namespace Ioc.Api.Mappings;

/// <summary>
/// Extension methods ánh xạ tường minh Entity -> Response DTO.
/// Nhanh, rõ ràng, dễ debug, tránh lỗi ẩn khi refactor so với reflection mapper.
/// </summary>
public static class CompanyMappings
{
    public static CompanySummaryResponse ToSummaryResponse(this CompanyEntity entity) =>
        new(
            Id: entity.Id,
            Name: entity.Name,
            TaxCode: entity.TaxCode,
            Address: entity.Address,
            CharterCapital: entity.CharterCapital,
            EstablishedDate: entity.EstablishedDate,
            IsActive: entity.IsActive,
            Industries: entity.Industries.AsReadOnly(),
            EmployeeCount: entity.EmployeeCount);

    public static CompanyDetailResponse ToDetailResponse(this CompanyEntity entity) =>
        new(
            Id: entity.Id,
            Name: entity.Name,
            TaxCode: entity.TaxCode,
            Address: entity.Address,
            CharterCapital: entity.CharterCapital,
            EstablishedDate: entity.EstablishedDate,
            Website: entity.Website,
            LastInspectionAt: entity.LastInspectionAt,
            IsActive: entity.IsActive,
            Industries: entity.Industries.AsReadOnly(),
            EmployeeCount: entity.EmployeeCount,
            ActiveEmployeeCount: entity.ActiveEmployeeCount,
            TotalMonthlyPayroll: entity.TotalMonthlyPayroll,
            CreatedAtUtc: entity.CreatedAtUtc,
            UpdatedAtUtc: entity.UpdatedAtUtc);
}
