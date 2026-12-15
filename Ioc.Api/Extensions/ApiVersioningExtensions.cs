using Asp.Versioning;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Ioc.Api.Extensions;

public static class ApiVersioningExtensions
{
    /// <summary>
    /// Cấu hình API Versioning chuẩn URL Segment (/api/v1/...) kết nối trực tiếp với OpenAPI .NET 10:
    /// - Tự động trả header `api-supported-versions` (và `api-deprecated-versions` khi có bản cũ).
    /// - Tự động sinh tài liệu OpenAPI riêng cho từng phiên bản (/openapi/v1.json, /openapi/v2.json...).
    /// </summary>
    public static IServiceCollection AddIocApiVersioning(this IServiceCollection services)
    {
        services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = false;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            })
            .AddOpenApi();

        // Tùy biến OpenApiInfo áp dụng tự động cho mọi phiên bản tài liệu (v1, v2...)
        services.ConfigureAll<OpenApiOptions>(options =>
        {
            options.AddDocumentTransformer((document, context, _) =>
            {
                document.Info = new OpenApiInfo
                {
                    Title = "IOC/ERP Backend API",
                    Version = context.DocumentName,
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
}
