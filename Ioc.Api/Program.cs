using System.Text.Json;
using System.Text.Json.Serialization;
using Ioc.Api.Common;
using Ioc.Api.Extensions;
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

// 2. Chuẩn hóa lỗi Model Binding / JSON sai kiểu về đúng format ApiResponse<object>
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(kv => kv.Value is { Errors.Count: > 0 })
            .ToDictionary(
                kv => string.IsNullOrWhiteSpace(kv.Key) ? "request" : kv.Key,
                kv => kv.Value!.Errors
                    .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                        ? "Giá trị không hợp lệ."
                        : e.ErrorMessage)
                    .ToArray());

        var response = ApiResponse<object>.ValidationFail(
            errors,
            fallbackMessage: "Dữ liệu gửi lên không đúng định dạng.",
            traceId: context.HttpContext.TraceIdentifier);

        return new BadRequestObjectResult(response);
    };
});

// 3. Đăng ký Options Pattern + Repository + Service vào DI Container
builder.Services.AddIocApplicationServices(builder.Configuration);

builder.Services.AddOpenApi();

var app = builder.Build();

// HTTP Request Pipeline (thứ tự middleware rất quan trọng!)
app.UseIocRequestPipeline();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
