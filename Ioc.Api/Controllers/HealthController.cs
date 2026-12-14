using Ioc.Api.Common;
using Ioc.Api.Configuration;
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
}
