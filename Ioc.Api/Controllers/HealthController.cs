using Ioc.Api.Common;
using Ioc.Api.Configuration;
using Ioc.Api.Exceptions;
using Ioc.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Ioc.Api.Controllers;

[Route("api/v1/health")]
public sealed class HealthController(
    IOptions<IocApiOptions> options,
    IHostEnvironment environment,
    ICompanyRepository companyRepository) : ApiControllerBase
{
    [HttpGet]
    public ActionResult<ApiResponse<object>> Check()
    {
        var payload = new
        {
            status = "Healthy",
            service = options.Value.ApplicationName,
            environment = environment.EnvironmentName,
            storageFile = Path.GetFileName(companyRepository.StoragePath),
            timestampUtc = DateTime.UtcNow
        };

        return OkResponse<object>(payload, "Hệ thống API đang hoạt động bình thường.");
    }

    /// <summary>
    /// Endpoint mô phỏng các loại exception để test GlobalExceptionHandler (CHỈ hoạt động ở môi trường Development).
    /// GET /api/v1/health/test-error?type=unhandled|notfound|conflict|business
    /// </summary>
    [HttpGet("test-error")]
    public ActionResult TestError([FromQuery] string type = "unhandled")
    {
        if (!environment.IsDevelopment())
            return NotFound();

        throw type.Trim().ToLowerInvariant() switch
        {
            "notfound" => new NotFoundException("Mô phỏng: Không tìm thấy doanh nghiệp cần tra cứu."),
            "conflict" => new ConflictException("Mô phỏng: Mã số thuế đã tồn tại trong hệ thống."),
            "business" => new BusinessRuleException("Mô phỏng: Doanh nghiệp đang tạm ngưng, không thể thêm nhân sự."),
            _ => new InvalidOperationException("Mô phỏng lỗi hệ thống bất ngờ (mất kết nối DB/I/O).")
        };
    }
}
