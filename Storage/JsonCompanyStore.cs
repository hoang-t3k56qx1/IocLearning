using System.Text.Json;
using IocLearning.Abstractions;
using IocLearning.Models;

namespace IocLearning.Storage;

public class StorageException : Exception
{
    public StorageException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

internal record EmployeeDto(
    string Type,
    string FullName,
    string Position,
    DateOnly JoinedDate,
    bool IsActive,
    decimal? BaseSalary,
    decimal? Allowance,
    decimal? HourlyRate,
    int? HoursWorked
);

internal record CompanyDto(
    string Name,
    string TaxCode,
    string Address,
    decimal CharterCapital,
    DateOnly EstablishedDate,
    string? Website,
    DateTime? LastInspectionAt,
    bool IsActive,
    List<string> Industries,
    List<EmployeeDto> Employees
);

// Chuyển từ `static class` -> `class` implement `ICompanyStore` để có thể tiêm (inject) qua DI
// C# 12 Primary Constructor: `JsonCompanyStore(string filePath)` nhận cấu hình từ ngoài vào
public class JsonCompanyStore(string filePath) : ICompanyStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public string StorageLocation => filePath;

    public bool Exists() => File.Exists(filePath);

    public async Task SaveAsync(IReadOnlyList<Company> companies, CancellationToken ct = default)
    {
        try
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            List<CompanyDto> dtos = companies.Select(ToDto).ToList();
            string json = JsonSerializer.Serialize(dtos, JsonOptions);
            await File.WriteAllTextAsync(filePath, json, ct);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new StorageException($"Khong co quyen ghi file tai: {filePath}", ex);
        }
        catch (IOException ex)
        {
            throw new StorageException($"Loi I/O khi ghi file JSON: {ex.Message}", ex);
        }
    }

    public async Task<List<Company>> LoadAsync(CancellationToken ct = default)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        try
        {
            string json = await File.ReadAllTextAsync(filePath, ct);
            if (string.IsNullOrWhiteSpace(json))
            {
                return [];
            }

            List<CompanyDto>? dtos = JsonSerializer.Deserialize<List<CompanyDto>>(json, JsonOptions);
            return dtos is null ? [] : dtos.Select(FromDto).ToList();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (JsonException ex)
        {
            throw new StorageException($"File JSON bi loi dinh dang: {ex.Message}", ex);
        }
        catch (IOException ex)
        {
            throw new StorageException($"Loi I/O khi doc file JSON: {ex.Message}", ex);
        }
    }

    private static CompanyDto ToDto(Company c) => new(
        Name: c.Name,
        TaxCode: c.TaxCode,
        Address: c.Address,
        CharterCapital: c.CharterCapital,
        EstablishedDate: c.EstablishedDate,
        Website: c.Website,
        LastInspectionAt: c.LastInspectionAt,
        IsActive: c.IsActive,
        Industries: c.Industries.ToList(),
        Employees: c.Employees.Select(ToEmployeeDto).ToList()
    );

    private static EmployeeDto ToEmployeeDto(Employee e) => e switch
    {
        FullTimeEmployee ft => new EmployeeDto(
            Type: "FullTime",
            FullName: ft.FullName,
            Position: ft.Position,
            JoinedDate: ft.JoinedDate,
            IsActive: ft.IsActive,
            BaseSalary: ft.BaseSalary,
            Allowance: ft.Allowance,
            HourlyRate: null,
            HoursWorked: null
        ),
        ContractEmployee ct => new EmployeeDto(
            Type: "Contract",
            FullName: ct.FullName,
            Position: ct.Position,
            JoinedDate: ct.JoinedDate,
            IsActive: ct.IsActive,
            BaseSalary: null,
            Allowance: null,
            HourlyRate: ct.HourlyRate,
            HoursWorked: ct.HoursWorked
        ),
        _ => throw new NotSupportedException($"Khong ho tro kieu nhan vien: {e.GetType().Name}")
    };

    private static Company FromDto(CompanyDto dto)
    {
        var company = new Company(
            name: dto.Name,
            taxCode: dto.TaxCode,
            address: dto.Address,
            charterCapital: dto.CharterCapital,
            establishedDate: dto.EstablishedDate,
            website: dto.Website,
            lastInspectionAt: dto.LastInspectionAt,
            isActive: true
        );

        foreach (string industry in dto.Industries)
        {
            company.AddIndustry(industry);
        }

        foreach (EmployeeDto empDto in dto.Employees)
        {
            Employee emp = empDto.Type switch
            {
                "FullTime" => new FullTimeEmployee(
                    empDto.FullName,
                    empDto.Position,
                    empDto.BaseSalary ?? 1m,
                    empDto.Allowance ?? 0m,
                    empDto.JoinedDate
                ),
                "Contract" => new ContractEmployee(
                    empDto.FullName,
                    empDto.Position,
                    empDto.HourlyRate ?? 1m,
                    empDto.HoursWorked ?? 0,
                    empDto.JoinedDate
                ),
                _ => throw new StorageException($"Loai nhan vien khong hop le trong JSON: '{empDto.Type}'")
            };

            if (!empDto.IsActive)
            {
                emp.Deactivate();
            }

            company.AddEmployee(emp);
        }

        if (!dto.IsActive)
        {
            company.Suspend();
        }

        return company;
    }
}
