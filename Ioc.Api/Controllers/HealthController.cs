using Asp.Versioning;
using Ioc.Api.Common;
using Ioc.Api.Configuration;
using Ioc.Api.Exceptions;
using Ioc.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Ioc.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/health")]
[Tags("System Health")]
public sealed class HealthController(
    IOptions<IocApiOptions> options,
    IHostEnvironment environment,
    ICompanyRepository companyRepository) : ApiControllerBase
{
    /// <summary>
    /// Kiểm tra tình trạng hoạt động và cấu hình hiện tại của API server.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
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
    /// </summary>
    [HttpGet("test-error")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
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
