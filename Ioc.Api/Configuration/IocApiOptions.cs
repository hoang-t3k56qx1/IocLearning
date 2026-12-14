namespace Ioc.Api.Configuration;

/// <summary>
/// Options Pattern (Strongly-Typed Configuration) ánh xạ từ section "IocApi" trong appsettings.json.
/// Thay vì đọc chuỗi rời rạc builder.Configuration["IocApi:DataFilePath"], ta tiêm IOptions&lt;IocApiOptions&gt;.
/// </summary>
public sealed class IocApiOptions
{
    public const string SectionName = "IocApi";

    public string ApplicationName { get; set; } = "IOC/ERP Backend API";
    public string DataFilePath { get; set; } = "Data/companies.json";
    public bool SeedSampleData { get; set; } = true;
    public int DefaultPageSize { get; set; } = 10;
    public int MaxPageSize { get; set; } = 100;
}
