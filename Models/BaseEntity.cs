namespace IocLearning.Models;

// abstract class: không thể khởi tạo trực tiếp bằng `new BaseEntity()`,
// chỉ dùng làm lớp cha để các Entity khác kế thừa lại Id và thời gian tạo/cập nhật.
public abstract class BaseEntity
{
    public Guid Id { get; }
    public DateTime CreatedAtUtc { get; }
    public DateTime? UpdatedAtUtc { get; private set; }

    protected BaseEntity()
    {
        Id = Guid.NewGuid();
        CreatedAtUtc = DateTime.UtcNow;
    }

    // protected: chỉ chính BaseEntity và các class con (Company, Employee...) mới gọi được
    protected void MarkUpdated()
    {
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
