using IocLearning.Models;

namespace IocLearning.Abstractions;

// Interface tầng nghiệp vụ: Console UI (hôm nay) hay Web API Controller (Phase 02)
// chỉ cần gọi qua ICompanyService mà không cần biết bên trong dùng JSON, Dictionary hay SQL.
public interface ICompanyService
{
    string StorageLocation { get; }
    IReadOnlyList<Company> GetAll();
    bool TryRegister(Company company);
    bool TryGetByTaxCode(string taxCode, out Company? company);
    PagedResult<Company> Search(
        string? keyword = null,
        string? industry = null,
        decimal? minCapital = null,
        bool onlyActive = false,
        int page = 1,
        int pageSize = 5);
    IReadOnlyList<Company> FilterByEmployees(int minEmployees, bool onlyActive = true);
    (int ActiveCount, int TotalEmployees, decimal TotalCapital) GetSummary();
    HashSet<string> GetAllIndustries();
    Dictionary<string, int> CountCompaniesByIndustry();
    IReadOnlyList<(string CompanyName, Employee Employee)> GetTopPaidEmployees(int top = 3);
    IEnumerable<IReportable> GetCombinedReportItems();
    Task<string> InitializeAsync(CancellationToken ct = default);
    Task SaveAsync(CancellationToken ct = default);
    Task<int> ReloadAsync(CancellationToken ct = default);
    Task<InspectionResult[]> InspectAllTaxComplianceAsync(CancellationToken ct = default);
}
