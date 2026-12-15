using Asp.Versioning;
using Ioc.Api.Common;
using Ioc.Api.Contracts.Companies;
using Ioc.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ioc.Api.Controllers;

/// <summary>
/// Quản lý thông tin doanh nghiệp trong hệ thống IOC/ERP.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/companies")]
[Tags("Companies")]
public sealed class CompaniesController(ICompanyService companyService) : ApiControllerBase
{
    /// <summary>
    /// Lấy danh sách doanh nghiệp có phân trang, tìm kiếm, lọc và sắp xếp.
    /// </summary>
    /// <remarks>
    /// Hỗ trợ lọc theo `keyword`, `industry`, `minCapital`, `maxCapital`, `onlyActive`;
    /// sắp xếp theo `sortBy` (`name`, `charterCapital`, `establishedDate`, `createdAtUtc`, `employeeCount`) và `sortDir` (`asc`|`desc`).
    /// </remarks>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CompanySummaryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<PagedResult<CompanySummaryResponse>>>> GetAll(
        [FromQuery] CompanyQueryRequest query,
        [FromHeader(Name = "X-Client-Platform")] string? clientPlatform = null,
        CancellationToken ct = default)
    {
        var result = await companyService.GetAllAsync(query, clientPlatform, ct);
        return FromServiceResult(result);
    }

    /// <summary>
    /// Lấy số liệu thống kê tổng quan doanh nghiệp (tổng số, đang hoạt động, tạm ngưng, nhân sự, vốn điều lệ).
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(ApiResponse<CompanySummaryStatsResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<CompanySummaryStatsResponse>>> GetSummary(
        CancellationToken ct = default)
    {
        var result = await companyService.GetSummaryAsync(ct);
        return FromServiceResult(result);
    }

    /// <summary>
    /// Xem chi tiết một doanh nghiệp theo mã định danh (Id).
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<CompanyDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CompanyDetailResponse>>> GetById(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await companyService.GetByIdAsync(id, ct);
        return FromServiceResult(result);
    }

    /// <summary>
    /// Tra cứu nhanh thông tin doanh nghiệp theo Mã số thuế.
    /// </summary>
    [HttpGet("by-tax-code/{taxCode}")]
    [ProducesResponseType(typeof(ApiResponse<CompanyDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CompanyDetailResponse>>> GetByTaxCode(
        [FromRoute] string taxCode,
        CancellationToken ct = default)
    {
        var result = await companyService.GetByTaxCodeAsync(taxCode, ct);
        return FromServiceResult(result);
    }

    /// <summary>
    /// Tạo mới một doanh nghiệp trong hệ thống.
    /// </summary>
    /// <remarks>
    /// Mã số thuế phải đúng chuẩn Việt Nam (10 chữ số hoặc `10 chữ số-3 chữ số`) và không được trùng với doanh nghiệp đã tồn tại.
    /// </remarks>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(ApiResponse<CompanyDetailResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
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

    /// <summary>
    /// Cập nhật thông tin doanh nghiệp (không cho phép thay đổi Mã số thuế và Ngày thành lập).
    /// </summary>
    [HttpPut("{id:guid}")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(ApiResponse<CompanyDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CompanyDetailResponse>>> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateCompanyRequest request,
        CancellationToken ct = default)
    {
        var result = await companyService.UpdateAsync(id, request, ct);
        return FromServiceResult(result);
    }

    /// <summary>
    /// Tạm ngưng hoạt động một doanh nghiệp.
    /// </summary>
    [HttpPost("{id:guid}/suspend")]
    [ProducesResponseType(typeof(ApiResponse<CompanyDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CompanyDetailResponse>>> Suspend(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await companyService.SuspendAsync(id, ct);
        return FromServiceResult(result);
    }

    /// <summary>
    /// Kích hoạt lại hoạt động của một doanh nghiệp.
    /// </summary>
    [HttpPost("{id:guid}/activate")]
    [ProducesResponseType(typeof(ApiResponse<CompanyDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CompanyDetailResponse>>> Activate(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await companyService.ActivateAsync(id, ct);
        return FromServiceResult(result);
    }

    /// <summary>
    /// Xóa một doanh nghiệp khỏi hệ thống.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await companyService.DeleteAsync(id, ct);
        return FromServiceResult(result);
    }
}
