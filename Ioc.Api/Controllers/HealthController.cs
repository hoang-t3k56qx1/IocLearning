using Ioc.Api.Common;
using Microsoft.AspNetCore.Mvc;

namespace Ioc.Api.Controllers;

[Route("api/v1/health")]
public sealed class HealthController : ApiControllerBase
{
    [HttpGet]
    public ActionResult<ApiResponse<object>> Check()
    {
        var payload = new
        {
            status = "Healthy",
            service = "Ioc.Api",
            timestampUtc = DateTime.UtcNow
        };

        return OkResponse<object>(payload, "Hệ thống API đang hoạt động bình thường.");
    }
}
