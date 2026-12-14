namespace IocLearning.Models;

// Nhân viên chính thức: lương cứng + phụ cấp
public class FullTimeEmployee : Employee
{
    public decimal BaseSalary { get; private set; }
    public decimal Allowance { get; private set; }

    public override string EmploymentType => "Chinh thuc";

    // `: base(...)` tương đương `: super(...)` trong Dart
    public FullTimeEmployee(
        string fullName,
        string position,
        decimal baseSalary,
        decimal allowance,
        DateOnly joinedDate)
        : base(fullName, position, joinedDate)
    {
        if (baseSalary <= 0)
            throw new ArgumentOutOfRangeException(nameof(baseSalary), "Luong co ban phai lon hon 0.");

        if (allowance < 0)
            throw new ArgumentOutOfRangeException(nameof(allowance), "Phu cap khong duoc am.");

        BaseSalary = baseSalary;
        Allowance = allowance;
    }

    // Đa hình (Polymorphism): cách tính lương riêng cho nhân viên chính thức
    public override decimal CalculateMonthlyPay() => BaseSalary + Allowance;

    public void UpdateBaseSalary(decimal newBaseSalary)
    {
        if (newBaseSalary <= 0)
            throw new ArgumentOutOfRangeException(nameof(newBaseSalary), "Luong moi phai lon hon 0.");

        BaseSalary = newBaseSalary;
        MarkUpdated();
    }
}
