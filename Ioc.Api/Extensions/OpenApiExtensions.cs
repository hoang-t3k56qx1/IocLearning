using Microsoft.OpenApi;

namespace Ioc.Api.Extensions;

public static class OpenApiExtensions
{
    /// <summary>
    /// Cấu hình tài liệu OpenAPI (chuẩn tích hợp sẵn của .NET 10) kèm mô tả tổng quan hệ thống IOC/ERP.
    /// </summary>
    public static IServiceCollection AddIocOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi("v1", options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info = new OpenApiInfo
                {
                    Title = "IOC/ERP Backend API",
                    Version = "v1",
                    Description =
                        "Tài liệu OpenAPI cho hệ thống quản lý doanh nghiệp IOC/ERP.\n\n" +
                        "**Quy ước Response thống nhất (`ApiResponse<T>`):**\n" +
                        "- Mọi endpoint đều trả `{ success, code, message, data, errors, traceId }`.\n" +
                        "- Hỗ trợ truyền header `X-Correlation-Id` để truy vết xuyên suốt giữa Client và Server.",
                    Contact = new OpenApiContact
                    {
                        Name = "IOC/ERP Backend Team"
                    }
                };

                return Task.CompletedTask;
            });
        });

        return services;
    }

    /// <summary>
    /// Bật OpenAPI JSON (/openapi/v1.json) và giao diện Swagger UI (/swagger) ở môi trường Development.
    /// </summary>
    public static WebApplication UseIocOpenApi(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
            return app;

        app.MapOpenApi();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "IOC/ERP API v1");
            options.RoutePrefix = "swagger";
            options.DocumentTitle = "IOC/ERP API Docs (v1)";
            options.DisplayRequestDuration();
        });

        return app;
    }
}
