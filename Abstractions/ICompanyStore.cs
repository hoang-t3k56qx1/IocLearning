using IocLearning.Models;

namespace IocLearning.Abstractions;

// SOLID (D - Dependency Inversion & O - Open/Closed):
// Service chỉ phụ thuộc vào ICompanyStore.
// Hôm nay dùng JsonCompanyStore (file JSON), mai đổi sang PostgresCompanyStore (EF Core)
// mà KHÔNG phải sửa 1 dòng code nào trong CompanyService!
public interface ICompanyStore
{
    string StorageLocation { get; }
    bool Exists();
    Task SaveAsync(IReadOnlyList<Company> companies, CancellationToken ct = default);
    Task<List<Company>> LoadAsync(CancellationToken ct = default);
}
