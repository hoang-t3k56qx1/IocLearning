namespace IocLearning.Models;

// Kế thừa 1 class cha (BaseEntity) + implement interface (IReportable)
public abstract class Employee : BaseEntity, IReportable
{
    public DateOnly JoinedDate { get; }
    public string FullName { get; private set; }
    public string Position { get; private set; }
    public bool IsActive { get; private set; }

    // Property abstract: lớp con bắt buộc tự khai báo loại hợp đồng
    public abstract string EmploymentType { get; }

    protected Employee(string fullName, string position, DateOnly joinedDate)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Ten nhan vien khong duoc de trong.", nameof(fullName));

        if (string.IsNullOrWhiteSpace(position))
            throw new ArgumentException("Chuc vu khong duoc de trong.", nameof(position));

        FullName = fullName.Trim();
        Position = position.Trim();
        JoinedDate = joinedDate;
        IsActive = true;
    }

    // abstract method: chưa có thân hàm, lớp con BẮT BUỘC dùng `override` để tính lương theo cách riêng
    public abstract decimal CalculateMonthlyPay();

    // virtual method: có cài đặt mặc định, lớp con CÓ THỂ `override` nếu muốn hiển thị chi tiết hơn
    public virtual string GenerateSummaryReport()
    {
        string status = IsActive ? "Dang lam" : "Da nghi";
        return $"[Nhan su - {EmploymentType}] {FullName} ({Position}) | Thu nhap/thang: {CalculateMonthlyPay():N0} VND | {status}";
    }

    public void UpdatePosition(string newPosition)
    {
        if (string.IsNullOrWhiteSpace(newPosition))
            throw new ArgumentException("Chuc vu moi khong duoc de trong.", nameof(newPosition));

        Position = newPosition.Trim();
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }
}
