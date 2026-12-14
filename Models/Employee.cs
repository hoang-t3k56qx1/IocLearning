namespace IocLearning.Models;

public class Employee
{
    // { get; } -> chỉ gán trong constructor (giống final trong Dart)
    public Guid Id { get; }
    public DateOnly JoinedDate { get; }

    // { get; private set; } -> bên ngoài chỉ đọc, muốn sửa phải qua method của class
    public string FullName { get; private set; }
    public string Position { get; private set; }
    public decimal Salary { get; private set; }
    public bool IsActive { get; private set; }

    public Employee(string fullName, string position, decimal salary, DateOnly joinedDate)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Ten nhan vien khong duoc de trong.", nameof(fullName));

        if (string.IsNullOrWhiteSpace(position))
            throw new ArgumentException("Chuc vu khong duoc de trong.", nameof(position));

        if (salary <= 0)
            throw new ArgumentOutOfRangeException(nameof(salary), "Luong phai lon hon 0.");

        Id = Guid.NewGuid();
        FullName = fullName.Trim();
        Position = position.Trim();
        Salary = salary;
        JoinedDate = joinedDate;
        IsActive = true;
    }

    // Method nghiệp vụ: có kiểm tra điều kiện thay vì cho gán trực tiếp Salary = -100
    public void UpdateSalary(decimal newSalary)
    {
        if (newSalary <= 0)
            throw new ArgumentOutOfRangeException(nameof(newSalary), "Luong moi phai lon hon 0.");

        Salary = newSalary;
    }

    public void UpdatePosition(string newPosition)
    {
        if (string.IsNullOrWhiteSpace(newPosition))
            throw new ArgumentException("Chuc vu moi khong duoc de trong.", nameof(newPosition));

        Position = newPosition.Trim();
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
