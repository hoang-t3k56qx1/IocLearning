using Ioc.Api.Common;
using Ioc.Api.Configuration;
using Ioc.Api.Contracts.Companies;
using Ioc.Api.Mappings;
using Ioc.Api.Models;
using Ioc.Api.Repositories;
using Microsoft.Extensions.Options;

namespace Ioc.Api.Services;

/// <summary>
/// Cài đặt nghiệp vụ Quản lý Doanh nghiệp.
/// Đăng ký vòng đời Scoped (1 instance cho mỗi HTTP request).
/// </summary>
public sealed class CompanyService(
    ICompanyRepository repository,
    IOptions<IocApiOptions> options,
    ILogger<CompanyService> logger) : ICompanyService
{
    public async Task<ServiceResult<PagedResult<CompanySummaryResponse>>> GetAllAsync(
        CompanyQueryRequest query,
        string? clientPlatform = null,
        CancellationToken ct = default)
    {
        IEnumerable<CompanyEntity> filtered = await repository.GetAllAsync(ct);

        // 1. Searching (tìm theo tên, mã số thuế hoặc địa chỉ)
        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            string kw = query.Keyword.Trim();
            filtered = filtered.Where(c =>
                c.Name.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                c.TaxCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                c.Address.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }

        // 2. Filtering
        if (!string.IsNullOrWhiteSpace(query.Industry))
        {
            string industry = query.Industry.Trim();
            filtered = filtered.Where(c =>
                c.Industries.Any(i => string.Equals(i, industry, StringComparison.OrdinalIgnoreCase)));
        }

        if (query.MinCapital.HasValue)
        {
            filtered = filtered.Where(c => c.CharterCapital >= query.MinCapital.Value);
        }

        if (query.MaxCapital.HasValue)
        {
            filtered = filtered.Where(c => c.CharterCapital <= query.MaxCapital.Value);
        }

        if (query.OnlyActive)
        {
            filtered = filtered.Where(c => c.IsActive);
        }

        // Materialize danh sách đã lọc để đếm tổng số bản ghi (TotalCount) chính xác trước khi cắt trang
        List<CompanyEntity> matched = filtered.ToList();
        int totalCount = matched.Count;

        // 3. Sorting theo whitelist an toàn
        bool isDesc = string.Equals(query.SortDir?.Trim(), "desc", StringComparison.OrdinalIgnoreCase);
        string sortBy = (query.SortBy ?? "name").Trim().ToLowerInvariant();

        IEnumerable<CompanyEntity> sorted = (sortBy, isDesc) switch
        {
            ("chartercapital", false) => matched.OrderBy(c => c.CharterCapital).ThenBy(c => c.Name),
            ("chartercapital", true) => matched.OrderByDescending(c => c.CharterCapital).ThenBy(c => c.Name),
            ("establisheddate", false) => matched.OrderBy(c => c.EstablishedDate).ThenBy(c => c.Name),
            ("establisheddate", true) => matched.OrderByDescending(c => c.EstablishedDate).ThenBy(c => c.Name),
            ("createdatutc", false) => matched.OrderBy(c => c.CreatedAtUtc),
            ("createdatutc", true) => matched.OrderByDescending(c => c.CreatedAtUtc),
            ("employeecount", false) => matched.OrderBy(c => c.EmployeeCount).ThenBy(c => c.Name),
            ("employeecount", true) => matched.OrderByDescending(c => c.EmployeeCount).ThenBy(c => c.Name),
            (_, true) => matched.OrderByDescending(c => c.Name, StringComparer.OrdinalIgnoreCase),
            _ => matched.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
        };

        // 4. Pagination (áp dụng DefaultPageSize & MaxPageSize từ appsettings.json)
        int defaultPageSize = options.Value.DefaultPageSize > 0 ? options.Value.DefaultPageSize : 10;
        int maxPageSize = options.Value.MaxPageSize > 0 ? options.Value.MaxPageSize : 100;
        int page = Math.Max(1, query.Page);
        int pageSize = Math.Clamp(query.PageSize ?? defaultPageSize, 1, maxPageSize);

        // 5. Cắt trang & Map sang Response DTO gọn nhẹ
        IReadOnlyList<CompanySummaryResponse> items = sorted
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => c.ToSummaryResponse())
            .ToList();

        var paged = new PagedResult<CompanySummaryResponse>(items, page, pageSize, totalCount);

        string msg = string.IsNullOrWhiteSpace(clientPlatform)
            ? "Lấy danh sách doanh nghiệp thành công."
            : $"Lấy danh sách doanh nghiệp thành công (client: {clientPlatform}).";

        return ServiceResult<PagedResult<CompanySummaryResponse>>.Ok(paged, msg);
    }

    public async Task<ServiceResult<CompanySummaryStatsResponse>> GetSummaryAsync(CancellationToken ct = default)
    {
        IReadOnlyList<CompanyEntity> companies = await repository.GetAllAsync(ct);
        int activeCount = companies.Count(c => c.IsActive);

        var stats = new CompanySummaryStatsResponse(
            TotalCompanies: companies.Count,
            ActiveCompanies: activeCount,
            SuspendedCompanies: companies.Count - activeCount,
            TotalEmployees: companies.Sum(c => c.EmployeeCount),
            TotalCharterCapital: companies.Sum(c => c.CharterCapital));

        return ServiceResult<CompanySummaryStatsResponse>.Ok(
            stats,
            "Lấy thống kê tổng quan doanh nghiệp thành công.");
    }

    public async Task<ServiceResult<CompanyDetailResponse>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        CompanyEntity? company = await repository.GetByIdAsync(id, ct);
        if (company is null)
        {
            return ServiceResult<CompanyDetailResponse>.Fail(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã định danh '{id}'.");
        }

        return ServiceResult<CompanyDetailResponse>.Ok(
            company.ToDetailResponse(),
            "Lấy chi tiết doanh nghiệp thành công.");
    }

    public async Task<ServiceResult<CompanyDetailResponse>> GetByTaxCodeAsync(string taxCode, CancellationToken ct = default)
    {
        string normalized = taxCode.Trim();
        CompanyEntity? company = await repository.GetByTaxCodeAsync(normalized, ct);
        if (company is null)
        {
            return ServiceResult<CompanyDetailResponse>.Fail(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã số thuế '{normalized}'.");
        }

        return ServiceResult<CompanyDetailResponse>.Ok(
            company.ToDetailResponse(),
            "Tra cứu doanh nghiệp theo mã số thuế thành công.");
    }

    public async Task<ServiceResult<CompanyDetailResponse>> CreateAsync(
        CreateCompanyRequest request,
        CancellationToken ct = default)
    {
        // Validation đầu vào (Required, Regex MST, Range, Url, NotInFutureDate...)
        // đã được ASP.NET Core kiểm tra tự động qua Data Annotations & IValidatableObject.
        // Tầng Service chỉ tập trung kiểm tra quy tắc nghiệp vụ (VD: trùng MST trong kho dữ liệu).
        string normalizedTaxCode = request.TaxCode.Trim();
        if (await repository.ExistsByTaxCodeAsync(normalizedTaxCode, ct))
        {
            return ServiceResult<CompanyDetailResponse>.Fail(
                StatusCodes.Status409Conflict,
                ApiErrorCodes.TaxCodeAlreadyExists,
                $"Doanh nghiệp với mã số thuế '{normalizedTaxCode}' đã tồn tại trong hệ thống.");
        }

        DateTime nowUtc = DateTime.UtcNow;
        var entity = new CompanyEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            TaxCode = normalizedTaxCode,
            Address = request.Address.Trim(),
            CharterCapital = request.CharterCapital,
            EstablishedDate = request.EstablishedDate,
            Website = string.IsNullOrWhiteSpace(request.Website) ? null : request.Website.Trim(),
            IsActive = true,
            Industries = NormalizeIndustries(request.Industries),
            CreatedAtUtc = nowUtc,
            UpdatedAtUtc = nowUtc
        };

        await repository.AddAsync(entity, ct);
        logger.LogInformation("Created company {CompanyId} (TaxCode: {TaxCode})", entity.Id, entity.TaxCode);

        return ServiceResult<CompanyDetailResponse>.Created(
            entity.ToDetailResponse(),
            "Tạo doanh nghiệp thành công.");
    }

    public async Task<ServiceResult<CompanyDetailResponse>> UpdateAsync(
        Guid id,
        UpdateCompanyRequest request,
        CancellationToken ct = default)
    {
        CompanyEntity? company = await repository.GetByIdAsync(id, ct);
        if (company is null)
        {
            return ServiceResult<CompanyDetailResponse>.Fail(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã định danh '{id}'.");
        }

        company.Name = request.Name.Trim();
        company.Address = request.Address.Trim();
        company.CharterCapital = request.CharterCapital;
        company.Website = string.IsNullOrWhiteSpace(request.Website) ? null : request.Website.Trim();
        if (request.Industries is not null)
        {
            company.Industries = NormalizeIndustries(request.Industries);
        }
        company.UpdatedAtUtc = DateTime.UtcNow;

        await repository.UpdateAsync(company, ct);

        return ServiceResult<CompanyDetailResponse>.Ok(
            company.ToDetailResponse(),
            "Cập nhật doanh nghiệp thành công.");
    }

    public async Task<ServiceResult<CompanyDetailResponse>> SuspendAsync(Guid id, CancellationToken ct = default)
    {
        CompanyEntity? company = await repository.GetByIdAsync(id, ct);
        if (company is null)
        {
            return ServiceResult<CompanyDetailResponse>.Fail(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã định danh '{id}'.");
        }

        company.IsActive = false;
        company.UpdatedAtUtc = DateTime.UtcNow;
        await repository.UpdateAsync(company, ct);

        return ServiceResult<CompanyDetailResponse>.Ok(
            company.ToDetailResponse(),
            $"Đã tạm ngưng hoạt động doanh nghiệp '{company.Name}'.");
    }

    public async Task<ServiceResult<CompanyDetailResponse>> ActivateAsync(Guid id, CancellationToken ct = default)
    {
        CompanyEntity? company = await repository.GetByIdAsync(id, ct);
        if (company is null)
        {
            return ServiceResult<CompanyDetailResponse>.Fail(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã định danh '{id}'.");
        }

        company.IsActive = true;
        company.UpdatedAtUtc = DateTime.UtcNow;
        await repository.UpdateAsync(company, ct);

        return ServiceResult<CompanyDetailResponse>.Ok(
            company.ToDetailResponse(),
            $"Đã kích hoạt lại doanh nghiệp '{company.Name}'.");
    }

    public async Task<ServiceResult<object>> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        CompanyEntity? company = await repository.GetByIdAsync(id, ct);
        if (company is null)
        {
            return ServiceResult<object>.Fail(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã định danh '{id}'.");
        }

        await repository.DeleteAsync(id, ct);
        logger.LogInformation("Deleted company {CompanyId} ({Name})", company.Id, company.Name);

        return ServiceResult<object>.Ok(null, $"Đã xóa doanh nghiệp '{company.Name}' thành công.");
    }

    private static List<string> NormalizeIndustries(IReadOnlyList<string>? industries) =>
        industries is null
            ? []
            : industries
                .Where(i => !string.IsNullOrWhiteSpace(i))
                .Select(i => i.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
}
