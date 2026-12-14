using IocLearning.Models;

namespace IocLearning.Abstractions;

// SOLID (I - Interface Segregation):
// Tách riêng interface kiểm tra thuế/môi trường thay vì nhồi chung vào ICompanyStore
public interface ITaxInspector
{
    Task<InspectionResult> CheckSingleCompanyAsync(Company company, CancellationToken ct = default);
    Task<InspectionResult[]> CheckAllParallelAsync(IReadOnlyList<Company> companies, CancellationToken ct = default);
}
