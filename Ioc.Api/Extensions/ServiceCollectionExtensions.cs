using Ioc.Api.Configuration;
using Ioc.Api.Repositories;
using Ioc.Api.Services;

namespace Ioc.Api.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Đăng ký toàn bộ cấu hình (Options Pattern) và các tầng ứng dụng vào DI Container.
    /// - Singleton: JsonCompanyRepository (quản lý SemaphoreSlim + cache đồng bộ file JSON)
    /// - Scoped:    CompanyService (1 instance cho mỗi HTTP request — chuẩn cho tầng nghiệp vụ)
    /// </summary>
    public static IServiceCollection AddIocApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<IocApiOptions>(
            configuration.GetSection(IocApiOptions.SectionName));

        services.AddSingleton<ICompanyRepository, JsonCompanyRepository>();
        services.AddScoped<ICompanyService, CompanyService>();

        return services;
    }
}
