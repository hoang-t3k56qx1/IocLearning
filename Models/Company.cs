namespace IocLearning.Models;

public class Company
{
    // Field private đặt tên theo quy ước _camelCase
    // Không expose List<Employee> ra ngoài để tránh bên ngoài gọi .Clear() hay .Add() bỏ qua rule
    private readonly List<Employee> _employees = [];

    public Guid Id { get; }
    public string TaxCode { get; }
    public DateOnly EstablishedDate { get; }

    public string Name { get; private set; }
    public string Address { get; private set; }
    public decimal CharterCapital { get; private set; }
    public string? Website { get; private set; }
    public DateTime? LastInspectionAt { get; private set; }
    public bool IsActive { get; private set; }

    // Expose dạng chỉ đọc (IReadOnlyList)
    public IReadOnlyList<Employee> Employees => _employees;

    // Computed properties (giống getter trong Dart)
    public int EmployeeCount => _employees.Count;

    public int ActiveEmployeeCount
    {
        get
        {
            int count = 0;
            foreach (var emp in _employees)
            {
                if (emp.IsActive) count++;
            }
            return count;
        }
    }

    public decimal TotalMonthlyPayroll
    {
        get
        {
            decimal total = 0m;
            foreach (var emp in _employees)
            {
                if (emp.IsActive) total += emp.Salary;
            }
            return total;
        }
    }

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

        Id = Guid.NewGuid();
        Name = name.Trim();
        TaxCode = taxCode.Trim();
        Address = address.Trim();
        CharterCapital = charterCapital;
        EstablishedDate = establishedDate;
        Website = string.IsNullOrWhiteSpace(website) ? null : website.Trim();
        LastInspectionAt = lastInspectionAt;
        IsActive = isActive;
    }

    // ===== CÁC METHOD NGHIỆP VỤ =====

    public void AddEmployee(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);

        if (!IsActive)
            throw new InvalidOperationException("Khong the them nhan vien vao doanh nghiep dang tam ngung.");

        _employees.Add(employee);
    }

    public void UpdateCharterCapital(decimal newCapital)
    {
        if (newCapital <= 0)
            throw new ArgumentOutOfRangeException(nameof(newCapital), "Von dieu le moi phai lon hon 0.");

        CharterCapital = newCapital;
    }

    public void UpdateWebsite(string? website)
    {
        Website = string.IsNullOrWhiteSpace(website) ? null : website.Trim();
    }

    public void RecordInspection(DateTime inspectedAtUtc)
    {
        LastInspectionAt = inspectedAtUtc.Kind == DateTimeKind.Utc
            ? inspectedAtUtc
            : inspectedAtUtc.ToUniversalTime();
    }

    public void Suspend() => IsActive = false;

    public void Activate() => IsActive = true;
}
