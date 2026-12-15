using System.Text.Encodings.Web;
using System.Text.Json;
using Ioc.Api.Configuration;
using Ioc.Api.Models;
using Microsoft.Extensions.Options;

namespace Ioc.Api.Repositories;

/// <summary>
/// Cài đặt ICompanyRepository lưu trữ xuống file JSON thực tế, an toàn đa luồng bằng SemaphoreSlim.
/// Đăng ký vòng đời Singleton để quản lý khóa đồng bộ ghi file giữa nhiều HTTP request song song.
/// </summary>
public sealed class JsonCompanyRepository : ICompanyRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly ILogger<JsonCompanyRepository> _logger;
    private readonly bool _seedSampleData;
    private List<CompanyEntity>? _cache;

    public string StoragePath { get; }

    public JsonCompanyRepository(
        IOptions<IocApiOptions> options,
        IHostEnvironment environment,
        ILogger<JsonCompanyRepository> logger)
    {
        _logger = logger;
        _seedSampleData = options.Value.SeedSampleData;

        string configuredPath = options.Value.DataFilePath;
        StoragePath = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(environment.ContentRootPath, configuredPath);
    }

    public async Task<IReadOnlyList<CompanyEntity>> GetAllAsync(CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            List<CompanyEntity> items = await EnsureLoadedAsync(ct);
            return items.ToList();
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<CompanyEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            List<CompanyEntity> items = await EnsureLoadedAsync(ct);
            return items.FirstOrDefault(c => c.Id == id);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<CompanyEntity?> GetByTaxCodeAsync(string taxCode, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            List<CompanyEntity> items = await EnsureLoadedAsync(ct);
            return items.FirstOrDefault(c =>
                string.Equals(c.TaxCode, taxCode, StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> ExistsByTaxCodeAsync(string taxCode, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            List<CompanyEntity> items = await EnsureLoadedAsync(ct);
            return items.Any(c =>
                string.Equals(c.TaxCode, taxCode, StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task AddAsync(CompanyEntity entity, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            List<CompanyEntity> items = await EnsureLoadedAsync(ct);
            items.Add(entity);
            await PersistAsync(items, ct);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task UpdateAsync(CompanyEntity entity, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            List<CompanyEntity> items = await EnsureLoadedAsync(ct);
            int idx = items.FindIndex(c => c.Id == entity.Id);
            if (idx >= 0)
            {
                items[idx] = entity;
                await PersistAsync(items, ct);
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            List<CompanyEntity> items = await EnsureLoadedAsync(ct);
            int removed = items.RemoveAll(c => c.Id == id);
            if (removed == 0)
                return false;

            await PersistAsync(items, ct);
            return true;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<List<CompanyEntity>> EnsureLoadedAsync(CancellationToken ct)
    {
        if (_cache is not null)
            return _cache;

        if (File.Exists(StoragePath))
        {
            await using FileStream stream = File.OpenRead(StoragePath);
            _cache = await JsonSerializer.DeserializeAsync<List<CompanyEntity>>(stream, JsonOptions, ct) ?? [];
            _logger.LogInformation("Loaded {Count} companies from {Path}", _cache.Count, StoragePath);
            return _cache;
        }

        _cache = _seedSampleData ? CreateSampleCompanies() : [];
        await PersistAsync(_cache, ct);
        _logger.LogInformation("Initialized company store with {Count} sample records at {Path}", _cache.Count, StoragePath);
        return _cache;
    }

    private async Task PersistAsync(List<CompanyEntity> items, CancellationToken ct)
    {
        string? directory = Path.GetDirectoryName(StoragePath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        string tempPath = $"{StoragePath}.tmp";
        await using (FileStream stream = File.Create(tempPath))
        {
            await JsonSerializer.SerializeAsync(stream, items, JsonOptions, ct);
        }

        File.Move(tempPath, StoragePath, overwrite: true);
    }

    private static List<CompanyEntity> CreateSampleCompanies() =>
    [
        new()
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Công ty TNHH Công nghệ Việt",
            TaxCode = "0101234567",
            Address = "Quận 1, TP. Hồ Chí Minh",
            CharterCapital = 15_000_000_000m,
            EstablishedDate = new DateOnly(2018, 5, 10),
            Website = "https://congngheviet.vn",
            LastInspectionAt = new DateTime(2026, 10, 1, 8, 0, 0, DateTimeKind.Utc),
            IsActive = true,
            Industries = ["CNTT", "Phần mềm"],
            EmployeeCount = 42,
            ActiveEmployeeCount = 40,
            TotalMonthlyPayroll = 980_000_000m,
            CreatedAtUtc = new DateTime(2026, 12, 1, 7, 0, 0, DateTimeKind.Utc),
            UpdatedAtUtc = new DateTime(2026, 12, 10, 8, 0, 0, DateTimeKind.Utc),
            InternalAuditNote = "BẢO MẬT NỘI BỘ: Đạt chuẩn thanh tra thuế quý 4/2026."
        },
        new()
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Công ty Cổ phần Hạ tầng Số IOC",
            TaxCode = "0319876543",
            Address = "Quận 7, TP. Hồ Chí Minh",
            CharterCapital = 50_000_000_000m,
            EstablishedDate = new DateOnly(2021, 3, 15),
            Website = "https://ioc-infra.vn",
            LastInspectionAt = new DateTime(2026, 11, 15, 9, 30, 0, DateTimeKind.Utc),
            IsActive = true,
            Industries = ["Hạ tầng số", "IoT"],
            EmployeeCount = 120,
            ActiveEmployeeCount = 115,
            TotalMonthlyPayroll = 2_750_000_000m,
            CreatedAtUtc = new DateTime(2026, 12, 2, 7, 0, 0, DateTimeKind.Utc),
            UpdatedAtUtc = new DateTime(2026, 12, 12, 10, 0, 0, DateTimeKind.Utc),
            InternalAuditNote = "BẢO MẬT NỘI BỘ: Cần kiểm tra định kỳ trạm cảm biến Q1/2027."
        },
        new()
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = "Công ty TNHH Giải pháp Giao thông Thông minh",
            TaxCode = "0312223334",
            Address = "Quận 3, TP. Hồ Chí Minh",
            CharterCapital = 8_500_000_000m,
            EstablishedDate = new DateOnly(2019, 9, 2),
            Website = "https://smart-traffic.vn",
            LastInspectionAt = new DateTime(2026, 8, 20, 6, 0, 0, DateTimeKind.Utc),
            IsActive = true,
            Industries = ["IoT", "Giao thông"],
            EmployeeCount = 28,
            ActiveEmployeeCount = 26,
            TotalMonthlyPayroll = 610_000_000m,
            CreatedAtUtc = new DateTime(2026, 12, 3, 7, 0, 0, DateTimeKind.Utc),
            UpdatedAtUtc = new DateTime(2026, 12, 11, 9, 0, 0, DateTimeKind.Utc),
            InternalAuditNote = "BẢO MẬT NỘI BỘ: Triển khai camera AI tại 12 nút giao."
        },
        new()
        {
            Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
            Name = "Công ty Cổ phần Môi trường Đô thị Xanh",
            TaxCode = "0105556667",
            Address = "Quận Cầu Giấy, Hà Nội",
            CharterCapital = 32_000_000_000m,
            EstablishedDate = new DateOnly(2015, 1, 20),
            Website = "https://dothixanh.vn",
            LastInspectionAt = new DateTime(2026, 9, 10, 7, 30, 0, DateTimeKind.Utc),
            IsActive = false,
            Industries = ["Môi trường", "Năng lượng xanh"],
            EmployeeCount = 85,
            ActiveEmployeeCount = 0,
            TotalMonthlyPayroll = 0m,
            CreatedAtUtc = new DateTime(2026, 12, 4, 7, 0, 0, DateTimeKind.Utc),
            UpdatedAtUtc = new DateTime(2026, 12, 13, 14, 0, 0, DateTimeKind.Utc),
            InternalAuditNote = "BẢO MẬT NỘI BỘ: Tạm ngưng để tái cơ cấu pháp nhân."
        },
        new()
        {
            Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
            Name = "Công ty TNHH Dữ liệu & AI Miền Trung",
            TaxCode = "0408889991",
            Address = "Quận Hải Châu, Đà Nẵng",
            CharterCapital = 120_000_000_000m,
            EstablishedDate = new DateOnly(2022, 6, 1),
            Website = "https://ai-mientrung.vn",
            LastInspectionAt = new DateTime(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc),
            IsActive = true,
            Industries = ["CNTT", "AI", "Hạ tầng số"],
            EmployeeCount = 210,
            ActiveEmployeeCount = 205,
            TotalMonthlyPayroll = 5_400_000_000m,
            CreatedAtUtc = new DateTime(2026, 12, 5, 7, 0, 0, DateTimeKind.Utc),
            UpdatedAtUtc = new DateTime(2026, 12, 14, 8, 0, 0, DateTimeKind.Utc),
            InternalAuditNote = "BẢO MẬT NỘI BỘ: Trung tâm dữ liệu Tier-3."
        }
    ];
}
