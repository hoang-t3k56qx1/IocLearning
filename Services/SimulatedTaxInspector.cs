using IocLearning.Abstractions;
using IocLearning.Models;

namespace IocLearning.Services;

// Chuyển từ `static class` -> `class` implement `ITaxInspector`
// Sau này có thể thay bằng `RealTaxApiInspector : ITaxInspector` gọi HTTP thật mà không sửa CompanyService
public class SimulatedTaxInspector : ITaxInspector
{
    public async Task<InspectionResult> CheckSingleCompanyAsync(
        Company company,
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        int simulatedDelayMs = Random.Shared.Next(500, 1000);
        await Task.Delay(simulatedDelayMs, ct);

        bool isCompliant = company.IsActive && company.ActiveEmployeeCount > 0;
        string note = isCompliant
            ? "Dat chuan thue & moi truong"
            : "Can ra soat (tam ngung hoac chua co nhan su)";

        return new InspectionResult(
            company.TaxCode,
            company.Name,
            isCompliant,
            note,
            simulatedDelayMs
        );
    }

    public async Task<InspectionResult[]> CheckAllParallelAsync(
        IReadOnlyList<Company> companies,
        CancellationToken ct = default)
    {
        IEnumerable<Task<InspectionResult>> tasks = companies
            .Select(c => CheckSingleCompanyAsync(c, ct));

        return await Task.WhenAll(tasks);
    }
}
