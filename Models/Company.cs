namespace IocLearning.Models;

// Kế thừa BaseEntity (có sẵn Id, CreatedAtUtc, UpdatedAtUtc) + implement IReportable
public class Company : BaseEntity, IReportable
{
    private readonly List<Employee> _employees = [];

    // HashSet<string>: tập hợp KHÔNG trùng lặp; StringComparer.OrdinalIgnoreCase giúp "FDI" và "fdi" được coi là giống nhau
    private readonly HashSet<string> _industries = new(StringComparer.OrdinalIgnoreCase);

    public string TaxCode { get; }
    public DateOnly EstablishedDate { get; }

    public string Name { get; private set; }
    public string Address { get; private set; }
    public decimal CharterCapital { get; private set; }
    public string? Website { get; private set; }
    public DateTime? LastInspectionAt { get; private set; }
    public bool IsActive { get; private set; }

    public IReadOnlyList<Employee> Employees => _employees;
    public IReadOnlySet<string> Industries => _industries;
    public int EmployeeCount => _employees.Count;

    // LINQ thay cho vòng lặp foreach thủ công — ngắn gọn và dễ đọc hơn hẳn
    public int ActiveEmployeeCount => _employees.Count(e => e.IsActive);

    // Đa hình + LINQ: lọc nhân viên đang làm việc rồi cộng tổng thu nhập
    public decimal TotalMonthlyPayroll => _employees
        .Where(e => e.IsActive)
        .Sum(e => e.CalculateMonthlyPay());

    public Company(
        string name,
        string taxCode,
        string address,
        decimal charterCapital,
        DateOnly establishedDate,
        string? website = null,
        DateTime? lastInspectionAt = null,
        bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ten doanh nghiep khong duoc de trong.", nameof(name));

        if (string.IsNullOrWhiteSpace(taxCode))
            throw new ArgumentException("Ma so thue khong duoc de trong.", nameof(taxCode));

        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Dia chi khong duoc de trong.", nameof(address));

        if (charterCapital <= 0)
            throw new ArgumentOutOfRangeException(nameof(charterCapital), "Von dieu le phai lon hon 0.");

        Name = name.Trim();
        TaxCode = taxCode.Trim();
        Address = address.Trim();
        CharterCapital = charterCapital;
        EstablishedDate = establishedDate;
        Website = string.IsNullOrWhiteSpace(website) ? null : website.Trim();
        LastInspectionAt = lastInspectionAt;
        IsActive = isActive;
    }

    public void AddEmployee(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);

        if (!IsActive)
            throw new InvalidOperationException("Khong the them nhan vien vao doanh nghiep dang tam ngung.");

        _employees.Add(employee);
        MarkUpdated();
    }

    // HashSet.Add trả về true nếu thêm mới thành công, trả về false nếu giá trị đã tồn tại
    public bool AddIndustry(string industry)
    {
        if (string.IsNullOrWhiteSpace(industry))
            throw new ArgumentException("Ten nganh nghe khong duoc de trong.", nameof(industry));

        bool added = _industries.Add(industry.Trim());
        if (added) MarkUpdated();
        return added;
    }

    public void UpdateCharterCapital(decimal newCapital)
    {
        if (newCapital <= 0)
            throw new ArgumentOutOfRangeException(nameof(newCapital), "Von dieu le moi phai lon hon 0.");

        CharterCapital = newCapital;
        MarkUpdated();
    }

    public void UpdateWebsite(string? website)
    {
        Website = string.IsNullOrWhiteSpace(website) ? null : website.Trim();
        MarkUpdated();
    }

    public void RecordInspection(DateTime inspectedAtUtc)
    {
        LastInspectionAt = inspectedAtUtc.Kind == DateTimeKind.Utc
            ? inspectedAtUtc
            : inspectedAtUtc.ToUniversalTime();
        MarkUpdated();
    }

    public void Suspend()
    {
        IsActive = false;
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }

    // Implement từ interface IReportable
    public string GenerateSummaryReport()
    {
        string status = IsActive ? "Dang hoat dong" : "Tam ngung";
        return $"[Doanh nghiep] {Name} (MST: {TaxCode}) | {status} | Nhan su: {ActiveEmployeeCount} | Quy luong: {TotalMonthlyPayroll:N0} VND/thang";
    }
}
