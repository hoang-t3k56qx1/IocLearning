using Ioc.Api.Models;

namespace Ioc.Api.Repositories;

/// <summary>
/// Abstraction tầng truy cập dữ liệu Doanh nghiệp.
/// Phase 02 dùng JsonCompanyRepository (file JSON); sang Phase 03 chỉ cần thay bằng EfCoreCompanyRepository
/// mà không phải sửa CompanyService hay CompaniesController (Open/Closed + Dependency Inversion).
/// </summary>
public interface ICompanyRepository
{
    string StoragePath { get; }
    Task<IReadOnlyList<CompanyEntity>> GetAllAsync(CancellationToken ct = default);
    Task<CompanyEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<CompanyEntity?> GetByTaxCodeAsync(string taxCode, CancellationToken ct = default);
    Task<bool> ExistsByTaxCodeAsync(string taxCode, CancellationToken ct = default);
    Task AddAsync(CompanyEntity entity, CancellationToken ct = default);
    Task UpdateAsync(CompanyEntity entity, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}
