using System.Text.Json;
using IocLearning.Models;

namespace IocLearning.Storage;

// Custom Exception: tách biệt lỗi đọc/ghi lưu trữ với lỗi nghiệp vụ (ArgumentException, InvalidOperationException)
public class StorageException : Exception
{
    public StorageException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

// ===== DTO (record) chuyên dùng để lưu/đọc JSON =====
// Lý do dùng DTO thay vì serialize thẳng Entity Company/Employee:
// 1. Entity có { get; private set; } và Employee là abstract class (có 2 lớp con).
// 2. DTO giữ cấu trúc JSON gọn gàng, ổn định, không phụ thuộc nội bộ của Domain Entity.
internal record EmployeeDto(
    string Type,              // "FullTime" hoặc "Contract"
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

public static class CompanyJsonStore
{
    // BEST PRACTICE .NET: tạo static readonly JsonSerializerOptions dùng lại nhiều lần
    // (không new JsonSerializerOptions() trong mỗi lần gọi để tránh tốn CPU/RAM)
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,                            // Format đẹp có xuống dòng, thụt lề
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase, // TaxCode -> "taxCode" (chuẩn REST API / Flutter)
        PropertyNameCaseInsensitive = true               // Đọc JSON không phân biệt hoa/thường
    };

    public static void SaveToFile(string filePath, IReadOnlyList<Company> companies)
    {
        try
        {
            // Tạo thư mục cha nếu chưa tồn tại (Path.GetDirectoryName an toàn đa nền tảng)
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            List<CompanyDto> dtos = companies.Select(ToDto).ToList();
            string json = JsonSerializer.Serialize(dtos, JsonOptions);
            File.WriteAllText(filePath, json);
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

    public static List<Company> LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        try
        {
            string json = File.ReadAllText(filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return [];
            }

            List<CompanyDto>? dtos = JsonSerializer.Deserialize<List<CompanyDto>>(json, JsonOptions);
            if (dtos is null)
            {
                return [];
            }

            return dtos.Select(FromDto).ToList();
        }
        catch (JsonException ex)
        {
            // Bắt riêng lỗi sai cú pháp JSON (file bị sửa tay hỏng cấu trúc)
            throw new StorageException($"File JSON bi loi dinh dang: {ex.Message}", ex);
        }
        catch (IOException ex)
        {
            throw new StorageException($"Loi I/O khi doc file JSON: {ex.Message}", ex);
        }
    }

    // ===== MAPPING: Entity <-> DTO =====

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
        // Khởi tạo tạm isActive: true để nạp được danh sách nhân viên cũ, sau đó mới Suspend() nếu cần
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
