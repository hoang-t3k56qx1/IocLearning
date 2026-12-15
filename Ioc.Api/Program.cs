using System.Text.Json;
using System.Text.Json.Serialization;
using Ioc.Api.Common;
using Ioc.Api.Extensions;
using Ioc.Api.Middleware;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký Controllers + cấu hình JSON Serialization chuẩn (System.Text.Json)
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
    });

// 2. Chuẩn hóa lỗi Model Binding & Data Annotations về đúng format ApiResponse<object>
// đồng thời đổi tên key lỗi sang camelCase (VD: "TaxCode" -> "taxCode") để khớp JSON/Flutter form
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(kv => kv.Value is { Errors.Count: > 0 })
            .GroupBy(kv => NormalizeModelStateKey(kv.Key))
            .ToDictionary(
                g => g.Key,
                g => g.SelectMany(kv => kv.Value!.Errors)
                    .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                        ? "Giá trị không hợp lệ."
                        : e.ErrorMessage)
                    .Distinct()
                    .ToArray());

        var response = ApiResponse<object>.ValidationFail(
            errors,
            fallbackMessage: "Dữ liệu gửi lên không đúng định dạng.",
            traceId: context.HttpContext.TraceIdentifier);

        return new BadRequestObjectResult(response);
    };
});

// 3. Đăng ký Global Exception Handler (.NET 8-10 IExceptionHandler) + ProblemDetails
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// 4. Đăng ký Options Pattern + Repository + Service vào DI Container
builder.Services.AddIocApplicationServices(builder.Configuration);

// 5. Đăng ký API Versioning (/api/v{version:apiVersion}/...) tích hợp OpenAPI theo từng phiên bản
builder.Services.AddIocApiVersioning();

var app = builder.Build();

// HTTP Request Pipeline (thứ tự middleware rất quan trọng!)
app.UseIocRequestPipeline();

// Chỉ bật OpenAPI JSON (/openapi/v1.json) & Swagger UI (/swagger) ở Development
app.UseIocOpenApi();

app.UseAuthorization();

app.MapControllers();

app.Run();

static string NormalizeModelStateKey(string key)
{
    if (string.IsNullOrWhiteSpace(key))
        return "request";

    // Bỏ tiền tố JSONPath "$." nếu lỗi đến từ System.Text.Json
    string cleaned = key.StartsWith("$.", StringComparison.Ordinal) ? key[2..] : key;
    if (string.IsNullOrWhiteSpace(cleaned))
        return "request";

    // Đổi từng đoạn sang camelCase (VD: "TaxCode" -> "taxCode", "Industries[0]" -> "industries[0]")
    string[] segments = cleaned.Split('.', StringSplitOptions.RemoveEmptyEntries);
    for (int i = 0; i < segments.Length; i++)
    {
        segments[i] = JsonNamingPolicy.CamelCase.ConvertName(segments[i]);
    }

    return string.Join('.', segments);
}
