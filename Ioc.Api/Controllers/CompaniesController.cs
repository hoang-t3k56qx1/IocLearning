using Ioc.Api.Common;
using Ioc.Api.Contracts.Companies;
using Ioc.Api.Mappings;
using Ioc.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ioc.Api.Controllers;

/// <summary>
/// Buổi 13: Tách hoàn toàn Domain Entity khỏi Request/Response DTO,
/// áp dụng Model Binding từ Route, Query, Body và Header.
/// </summary>
[Route("api/v1/companies")]
public sealed class CompaniesController : ApiControllerBase
{
    private static readonly List<CompanyEntity> Companies =
    [
        new()
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Công ty TNHH Công nghệ Việt",
            TaxCode = "0101234567",
            Address = "Quận 1, TP. Hồ Chí Minh",
            CharterCapital = 15_000_000_000m,
            EstablishedDate = new DateOnly(2018, 5, 10),
            Website = "https://congngheviet.vn",
            LastInspectionAt = new DateTime(2026, 10, 1, 8, 0, 0, DateTimeKind.Utc),
            IsActive = true,
            Industries = ["CNTT", "Phần mềm"],
            EmployeeCount = 42,
            ActiveEmployeeCount = 40,
            TotalMonthlyPayroll = 980_000_000m,
            CreatedAtUtc = new DateTime(2026, 12, 1, 7, 0, 0, DateTimeKind.Utc),
            UpdatedAtUtc = new DateTime(2026, 12, 10, 8, 0, 0, DateTimeKind.Utc),
            InternalAuditNote = "BẢO MẬT NỘI BỘ: Đạt chuẩn thanh tra thuế quý 4/2026."
        },
        new()
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Công ty Cổ phần Hạ tầng Số IOC",
            TaxCode = "0319876543",
            Address = "Quận 7, TP. Hồ Chí Minh",
            CharterCapital = 50_000_000_000m,
            EstablishedDate = new DateOnly(2021, 3, 15),
            Website = "https://ioc-infra.vn",
            LastInspectionAt = new DateTime(2026, 11, 15, 9, 30, 0, DateTimeKind.Utc),
            IsActive = true,
            Industries = ["Hạ tầng số", "IoT"],
            EmployeeCount = 120,
            ActiveEmployeeCount = 115,
            TotalMonthlyPayroll = 2_750_000_000m,
            CreatedAtUtc = new DateTime(2026, 12, 2, 7, 0, 0, DateTimeKind.Utc),
            UpdatedAtUtc = new DateTime(2026, 12, 12, 10, 0, 0, DateTimeKind.Utc),
            InternalAuditNote = "BẢO MẬT NỘI BỘ: Cần kiểm tra định kỳ trạm cảm biến Q1/2027."
        }
    ];

    // GET /api/v1/companies?keyword=...&industry=...&minCapital=...&onlyActive=true
    [HttpGet]
    public ActionResult<ApiResponse<IReadOnlyList<CompanySummaryResponse>>> GetAll(
        [FromQuery] CompanyQueryRequest query,
        [FromHeader(Name = "X-Client-Platform")] string? clientPlatform = null)
    {
        IEnumerable<CompanyEntity> filtered = Companies;

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            string kw = query.Keyword.Trim();
            filtered = filtered.Where(c =>
                c.Name.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                c.TaxCode.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }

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

        if (query.OnlyActive)
        {
            filtered = filtered.Where(c => c.IsActive);
        }

        // Map Entity -> CompanySummaryResponse (chỉ trả dữ liệu gọn, không lộ InternalAuditNote)
        IReadOnlyList<CompanySummaryResponse> items = filtered
            .Select(c => c.ToSummaryResponse())
            .ToList();

        string msg = string.IsNullOrWhiteSpace(clientPlatform)
            ? "Lấy danh sách doanh nghiệp thành công."
            : $"Lấy danh sách doanh nghiệp thành công (client: {clientPlatform}).";

        return OkResponse(items, msg);
    }

    // GET /api/v1/companies/summary
    [HttpGet("summary")]
    public ActionResult<ApiResponse<CompanySummaryStatsResponse>> GetSummary()
    {
        int activeCount = Companies.Count(c => c.IsActive);
        var stats = new CompanySummaryStatsResponse(
            TotalCompanies: Companies.Count,
            ActiveCompanies: activeCount,
            SuspendedCompanies: Companies.Count - activeCount,
            TotalEmployees: Companies.Sum(c => c.EmployeeCount),
            TotalCharterCapital: Companies.Sum(c => c.CharterCapital));

        return OkResponse(stats, "Lấy thống kê tổng quan doanh nghiệp thành công.");
    }

    // GET /api/v1/companies/{id:guid}
    [HttpGet("{id:guid}")]
    public ActionResult<ApiResponse<CompanyDetailResponse>> GetById([FromRoute] Guid id)
    {
        CompanyEntity? company = Companies.FirstOrDefault(c => c.Id == id);
        if (company is null)
        {
            return ErrorResponse<CompanyDetailResponse>(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã định danh '{id}'.");
        }

        return OkResponse(company.ToDetailResponse(), "Lấy chi tiết doanh nghiệp thành công.");
    }

    // GET /api/v1/companies/by-tax-code/{taxCode}
    [HttpGet("by-tax-code/{taxCode}")]
    public ActionResult<ApiResponse<CompanyDetailResponse>> GetByTaxCode([FromRoute] string taxCode)
    {
        CompanyEntity? company = Companies.FirstOrDefault(
            c => string.Equals(c.TaxCode, taxCode.Trim(), StringComparison.OrdinalIgnoreCase));

        if (company is null)
        {
            return ErrorResponse<CompanyDetailResponse>(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã số thuế '{taxCode}'.");
        }

        return OkResponse(company.ToDetailResponse(), "Tra cứu doanh nghiệp theo mã số thuế thành công.");
    }

    // POST /api/v1/companies
    [HttpPost]
    public ActionResult<ApiResponse<CompanyDetailResponse>> Create([FromBody] CreateCompanyRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(request.Name))
            errors["name"] = ["Tên doanh nghiệp không được để trống."];
        if (string.IsNullOrWhiteSpace(request.TaxCode))
            errors["taxCode"] = ["Mã số thuế không được để trống."];
        if (string.IsNullOrWhiteSpace(request.Address))
            errors["address"] = ["Địa chỉ doanh nghiệp không được để trống."];
        if (request.CharterCapital <= 0)
            errors["charterCapital"] = ["Vốn điều lệ phải lớn hơn 0."];

        if (errors.Count > 0)
        {
            return BadRequest(ApiResponse<CompanyDetailResponse>.ValidationFail(errors, traceId: TraceId));
        }

        string normalizedTaxCode = request.TaxCode.Trim();
        bool duplicated = Companies.Any(
            c => string.Equals(c.TaxCode, normalizedTaxCode, StringComparison.OrdinalIgnoreCase));

        if (duplicated)
        {
            return ErrorResponse<CompanyDetailResponse>(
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

        Companies.Add(entity);

        return CreatedResponse(
            nameof(GetById),
            new { id = entity.Id },
            entity.ToDetailResponse(),
            "Tạo doanh nghiệp thành công.");
    }

    // PUT /api/v1/companies/{id:guid}
    [HttpPut("{id:guid}")]
    public ActionResult<ApiResponse<CompanyDetailResponse>> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateCompanyRequest request)
    {
        CompanyEntity? company = Companies.FirstOrDefault(c => c.Id == id);
        if (company is null)
        {
            return ErrorResponse<CompanyDetailResponse>(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã định danh '{id}'.");
        }

        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(request.Name))
            errors["name"] = ["Tên doanh nghiệp không được để trống."];
        if (string.IsNullOrWhiteSpace(request.Address))
            errors["address"] = ["Địa chỉ doanh nghiệp không được để trống."];
        if (request.CharterCapital <= 0)
            errors["charterCapital"] = ["Vốn điều lệ phải lớn hơn 0."];

        if (errors.Count > 0)
        {
            return BadRequest(ApiResponse<CompanyDetailResponse>.ValidationFail(errors, traceId: TraceId));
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

        return OkResponse(company.ToDetailResponse(), "Cập nhật doanh nghiệp thành công.");
    }

    // POST /api/v1/companies/{id:guid}/suspend
    [HttpPost("{id:guid}/suspend")]
    public ActionResult<ApiResponse<CompanyDetailResponse>> Suspend([FromRoute] Guid id)
    {
        CompanyEntity? company = Companies.FirstOrDefault(c => c.Id == id);
        if (company is null)
        {
            return ErrorResponse<CompanyDetailResponse>(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã định danh '{id}'.");
        }

        company.IsActive = false;
        company.UpdatedAtUtc = DateTime.UtcNow;

        return OkResponse(company.ToDetailResponse(), $"Đã tạm ngưng hoạt động doanh nghiệp '{company.Name}'.");
    }

    // POST /api/v1/companies/{id:guid}/activate
    [HttpPost("{id:guid}/activate")]
    public ActionResult<ApiResponse<CompanyDetailResponse>> Activate([FromRoute] Guid id)
    {
        CompanyEntity? company = Companies.FirstOrDefault(c => c.Id == id);
        if (company is null)
        {
            return ErrorResponse<CompanyDetailResponse>(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã định danh '{id}'.");
        }

        company.IsActive = true;
        company.UpdatedAtUtc = DateTime.UtcNow;

        return OkResponse(company.ToDetailResponse(), $"Đã kích hoạt lại doanh nghiệp '{company.Name}'.");
    }

    // DELETE /api/v1/companies/{id:guid}
    [HttpDelete("{id:guid}")]
    public ActionResult<ApiResponse<object>> Delete([FromRoute] Guid id)
    {
        CompanyEntity? company = Companies.FirstOrDefault(c => c.Id == id);
        if (company is null)
        {
            return ErrorResponse<object>(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã định danh '{id}'.");
        }

        Companies.Remove(company);

        return OkResponse<object>(null, $"Đã xóa doanh nghiệp '{company.Name}' thành công.");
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
