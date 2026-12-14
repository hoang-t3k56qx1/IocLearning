namespace IocLearning.Models;

// Nhân viên hợp đồng / thời vụ: tính lương theo đơn giá giờ x số giờ làm
public class ContractEmployee : Employee
{
    public decimal HourlyRate { get; private set; }
    public int HoursWorked { get; private set; }

    public override string EmploymentType => "Hop dong";

    public ContractEmployee(
        string fullName,
        string position,
        decimal hourlyRate,
        int hoursWorked,
        DateOnly joinedDate)
        : base(fullName, position, joinedDate)
    {
        if (hourlyRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(hourlyRate), "Don gia gio phai lon hon 0.");

        if (hoursWorked < 0)
            throw new ArgumentOutOfRangeException(nameof(hoursWorked), "So gio lam khong duoc am.");

        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }

    // Đa hình (Polymorphism): cách tính lương riêng cho nhân viên hợp đồng
    public override decimal CalculateMonthlyPay() => HourlyRate * HoursWorked;

    // Ghi đè (override) thêm thông tin số giờ làm lên báo cáo mặc định của lớp cha
    public override string GenerateSummaryReport()
    {
        return $"{base.GenerateSummaryReport()} ({HoursWorked}h x {HourlyRate:N0} VND/h)";
    }

    public void LogHours(int additionalHours)
    {
        if (additionalHours <= 0)
            throw new ArgumentOutOfRangeException(nameof(additionalHours), "So gio cong them phai lon hon 0.");

        HoursWorked += additionalHours;
        MarkUpdated();
    }
}
