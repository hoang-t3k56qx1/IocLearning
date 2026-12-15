using Ioc.Api.Common;
using Ioc.Api.Contracts.Companies;
using Ioc.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ioc.Api.Controllers;

/// <summary>
/// Buổi 15: Controller siêu mỏng (Thin Controller).
/// Toàn bộ nghiệp vụ nằm trong ICompanyService và lưu trữ nằm trong ICompanyRepository,
/// được tiêm tự động qua Dependency Injection (Primary Constructor).
/// </summary>
[Route("api/v1/companies")]
public sealed class CompaniesController(ICompanyService companyService) : ApiControllerBase
{
    // GET /api/v1/companies?keyword=...&industry=...&minCapital=...&maxCapital=...&onlyActive=true&sortBy=charterCapital&sortDir=desc&page=1&pageSize=2
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<CompanySummaryResponse>>>> GetAll(
        [FromQuery] CompanyQueryRequest query,
        [FromHeader(Name = "X-Client-Platform")] string? clientPlatform = null,
        CancellationToken ct = default)
    {
        var result = await companyService.GetAllAsync(query, clientPlatform, ct);
        return FromServiceResult(result);
    }

    // GET /api/v1/companies/summary
    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<CompanySummaryStatsResponse>>> GetSummary(
        CancellationToken ct = default)
    {
        var result = await companyService.GetSummaryAsync(ct);
        return FromServiceResult(result);
    }

    // GET /api/v1/companies/{id:guid}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<CompanyDetailResponse>>> GetById(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await companyService.GetByIdAsync(id, ct);
        return FromServiceResult(result);
    }

    // GET /api/v1/companies/by-tax-code/{taxCode}
    [HttpGet("by-tax-code/{taxCode}")]
    public async Task<ActionResult<ApiResponse<CompanyDetailResponse>>> GetByTaxCode(
        [FromRoute] string taxCode,
        CancellationToken ct = default)
    {
        var result = await companyService.GetByTaxCodeAsync(taxCode, ct);
        return FromServiceResult(result);
    }

    // POST /api/v1/companies
    [HttpPost]
    public async Task<ActionResult<ApiResponse<CompanyDetailResponse>>> Create(
        [FromBody] CreateCompanyRequest request,
        CancellationToken ct = default)
    {
        var result = await companyService.CreateAsync(request, ct);
        if (!result.IsSuccess || result.Data is null)
            return FromServiceResult(result);

        return CreatedResponse(
            nameof(GetById),
            new { id = result.Data.Id },
            result.Data,
            result.Message);
    }

    // PUT /api/v1/companies/{id:guid}
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<CompanyDetailResponse>>> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateCompanyRequest request,
        CancellationToken ct = default)
    {
        var result = await companyService.UpdateAsync(id, request, ct);
        return FromServiceResult(result);
    }

    // POST /api/v1/companies/{id:guid}/suspend
    [HttpPost("{id:guid}/suspend")]
    public async Task<ActionResult<ApiResponse<CompanyDetailResponse>>> Suspend(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await companyService.SuspendAsync(id, ct);
        return FromServiceResult(result);
    }

    // POST /api/v1/companies/{id:guid}/activate
    [HttpPost("{id:guid}/activate")]
    public async Task<ActionResult<ApiResponse<CompanyDetailResponse>>> Activate(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await companyService.ActivateAsync(id, ct);
        return FromServiceResult(result);
    }

    // DELETE /api/v1/companies/{id:guid}
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await companyService.DeleteAsync(id, ct);
        return FromServiceResult(result);
    }
}
