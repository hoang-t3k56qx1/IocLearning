namespace Ioc.Api.Extensions;

public static class OpenApiExtensions
{
    /// <summary>
    /// Bật OpenAPI JSON theo từng phiên bản (/openapi/v1.json, ...) và giao diện Swagger UI (/swagger)
    /// chỉ ở môi trường Development.
    /// </summary>
    public static WebApplication UseIocOpenApi(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
            return app;

        app.MapOpenApi().WithDocumentPerVersion();

        app.UseSwaggerUI(options =>
        {
            foreach (var description in app.DescribeApiVersions())
            {
                options.SwaggerEndpoint(
                    $"/openapi/{description.GroupName}.json",
                    $"IOC/ERP API {description.GroupName.ToUpperInvariant()}");
            }

            options.RoutePrefix = "swagger";
            options.DocumentTitle = "IOC/ERP API Docs";
            options.DisplayRequestDuration();
        });

        return app;
    }
}
