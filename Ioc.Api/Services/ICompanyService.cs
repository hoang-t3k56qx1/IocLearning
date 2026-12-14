using Ioc.Api.Common;
using Ioc.Api.Contracts.Companies;

namespace Ioc.Api.Services;

/// <summary>
/// Tầng nghiệp vụ (Application/Service Layer) cho module Doanh nghiệp.
/// Controller chỉ gọi qua interface này và ánh xạ ServiceResult sang HTTP Response.
/// </summary>
public interface ICompanyService
{
    Task<ServiceResult<IReadOnlyList<CompanySummaryResponse>>> GetAllAsync(
        CompanyQueryRequest query,
        string? clientPlatform = null,
        CancellationToken ct = default);

    Task<ServiceResult<CompanySummaryStatsResponse>> GetSummaryAsync(CancellationToken ct = default);
    Task<ServiceResult<CompanyDetailResponse>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ServiceResult<CompanyDetailResponse>> GetByTaxCodeAsync(string taxCode, CancellationToken ct = default);
    Task<ServiceResult<CompanyDetailResponse>> CreateAsync(CreateCompanyRequest request, CancellationToken ct = default);
    Task<ServiceResult<CompanyDetailResponse>> UpdateAsync(Guid id, UpdateCompanyRequest request, CancellationToken ct = default);
    Task<ServiceResult<CompanyDetailResponse>> SuspendAsync(Guid id, CancellationToken ct = default);
    Task<ServiceResult<CompanyDetailResponse>> ActivateAsync(Guid id, CancellationToken ct = default);
    Task<ServiceResult<object>> DeleteAsync(Guid id, CancellationToken ct = default);
}
