using Ioc.Api.Common;
using Microsoft.AspNetCore.Mvc;

namespace Ioc.Api.Controllers;

/// <summary>
/// Buổi 12: Controller đầu tiên minh họa Attribute Routing, Route Constraints và HTTP Verbs.
/// Lưu ý: Dữ liệu đang lưu tạm in-memory để tập trung vào Routing & Controller;
/// sang Buổi 13 sẽ tách DTO chuẩn và Buổi 15 sẽ tiêm ICompanyService qua DI.
/// </summary>
[Route("api/v1/companies")]
public sealed class CompaniesController : ApiControllerBase
{
    // Dữ liệu mẫu tạm thời trong bộ nhớ (static để giữ giữa các HTTP request)
    private static readonly List<CompanyItem> Companies =
    [
        new(
            Id: Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name: "Công ty TNHH Công nghệ Việt",
            TaxCode: "0101234567",
            Address: "Quận 1, TP. Hồ Chí Minh",
            CharterCapital: 15_000_000_000m,
            EstablishedDate: new DateOnly(2018, 5, 10),
            IsActive: true),
        new(
            Id: Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name: "Công ty Cổ phần Hạ tầng Số IOC",
            TaxCode: "0319876543",
            Address: "Quận 7, TP. Hồ Chí Minh",
            CharterCapital: 50_000_000_000m,
            EstablishedDate: new DateOnly(2021, 3, 15),
            IsActive: true)
    ];

    // GET /api/v1/companies
    [HttpGet]
    public ActionResult<ApiResponse<IReadOnlyList<CompanyItem>>> GetAll()
    {
        return OkResponse<IReadOnlyList<CompanyItem>>(
            Companies,
            "Lấy danh sách doanh nghiệp thành công.");
    }

    // GET /api/v1/companies/{id:guid}
    // Route constraint `:guid` đảm bảo chỉ khớp khi `id` đúng định dạng Guid
    [HttpGet("{id:guid}")]
    public ActionResult<ApiResponse<CompanyItem>> GetById(Guid id)
    {
        CompanyItem? company = Companies.FirstOrDefault(c => c.Id == id);
        if (company is null)
        {
            return ErrorResponse<CompanyItem>(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã định danh '{id}'.");
        }

        return OkResponse(company, "Lấy chi tiết doanh nghiệp thành công.");
    }

    // GET /api/v1/companies/by-tax-code/{taxCode}
    [HttpGet("by-tax-code/{taxCode}")]
    public ActionResult<ApiResponse<CompanyItem>> GetByTaxCode(string taxCode)
    {
        CompanyItem? company = Companies.FirstOrDefault(
            c => string.Equals(c.TaxCode, taxCode.Trim(), StringComparison.OrdinalIgnoreCase));

        if (company is null)
        {
            return ErrorResponse<CompanyItem>(
                StatusCodes.Status404NotFound,
                ApiErrorCodes.CompanyNotFound,
                $"Không tìm thấy doanh nghiệp với mã số thuế '{taxCode}'.");
        }

        return OkResponse(company, "Tra cứu doanh nghiệp theo mã số thuế thành công.");
    }

    // POST /api/v1/companies
    [HttpPost]
    public ActionResult<ApiResponse<CompanyItem>> Create([FromBody] CreateCompanyInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.TaxCode))
        {
            var errors = new Dictionary<string, string[]>();
            if (string.IsNullOrWhiteSpace(input.Name))
                errors["name"] = ["Tên doanh nghiệp không được để trống."];
            if (string.IsNullOrWhiteSpace(input.TaxCode))
                errors["taxCode"] = ["Mã số thuế không được để trống."];

            return BadRequest(ApiResponse<CompanyItem>.ValidationFail(errors, traceId: TraceId));
        }

        bool duplicated = Companies.Any(
            c => string.Equals(c.TaxCode, input.TaxCode.Trim(), StringComparison.OrdinalIgnoreCase));

        if (duplicated)
        {
            return ErrorResponse<CompanyItem>(
                StatusCodes.Status409Conflict,
                ApiErrorCodes.TaxCodeAlreadyExists,
                $"Doanh nghiệp với mã số thuế '{input.TaxCode.Trim()}' đã tồn tại trong hệ thống.");
        }

        var created = new CompanyItem(
            Id: Guid.NewGuid(),
            Name: input.Name.Trim(),
            TaxCode: input.TaxCode.Trim(),
            Address: input.Address?.Trim() ?? string.Empty,
            CharterCapital: input.CharterCapital,
            EstablishedDate: input.EstablishedDate,
            IsActive: true);

        Companies.Add(created);

        // Trả về 201 Created kèm header Location trỏ tới GET /api/v1/companies/{id}
        return CreatedResponse(
            nameof(GetById),
            new { id = created.Id },
            created,
            "Tạo doanh nghiệp thành công.");
    }

    // DELETE /api/v1/companies/{id:guid}
    [HttpDelete("{id:guid}")]
    public ActionResult<ApiResponse<object>> Delete(Guid id)
    {
        CompanyItem? company = Companies.FirstOrDefault(c => c.Id == id);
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
}

public sealed record CompanyItem(
    Guid Id,
    string Name,
    string TaxCode,
    string Address,
    decimal CharterCapital,
    DateOnly EstablishedDate,
    bool IsActive);

public sealed record CreateCompanyInput(
    string Name,
    string TaxCode,
    string? Address,
    decimal CharterCapital,
    DateOnly EstablishedDate);
