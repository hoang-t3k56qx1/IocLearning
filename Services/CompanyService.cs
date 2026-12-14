using IocLearning.Abstractions;
using IocLearning.Models;
using IocLearning.Storage;

namespace IocLearning.Services;

// DEPENDENCY INJECTION (Constructor Injection):
// CompanyService KHÔNG tự `new JsonCompanyStore()` hay `new SimulatedTaxInspector()` bên trong.
// Nó chỉ nhận vào 2 interface (`ICompanyStore`, `ITaxInspector`) -> dễ test, dễ thay thế!
public class CompanyService : ICompanyService
{
    private readonly ICompanyStore _store;
    private readonly ITaxInspector _taxInspector;
    private readonly CompanyRegistry _registry = new();

    public CompanyService(ICompanyStore store, ITaxInspector taxInspector)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _taxInspector = taxInspector ?? throw new ArgumentNullException(nameof(taxInspector));
    }

    public string StorageLocation => _store.StorageLocation;

    public async Task<string> InitializeAsync(CancellationToken ct = default)
    {
        if (_store.Exists())
        {
            try
            {
                var loaded = await _store.LoadAsync(ct);
                _registry.ReplaceAll(loaded);
                return $"Da nap {loaded.Count} doanh nghiep tu: {_store.StorageLocation}";
            }
            catch (StorageException ex)
            {
                SeedSampleData();
                return $"[Canh bao] Khong the doc du lieu ({ex.Message}). Da chuyen sang du lieu mau.";
            }
        }

        SeedSampleData();
        return "Chua co file du lieu -> da khoi tao du lieu mau (chon muc 12 de luu).";
    }

    public IReadOnlyList<Company> GetAll() => _registry.Companies;

    public bool TryRegister(Company company) => _registry.TryRegister(company);

    public bool TryGetByTaxCode(string taxCode, out Company? company) =>
        _registry.TryGetByTaxCode(taxCode, out company);

    public PagedResult<Company> Search(
        string? keyword = null,
        string? industry = null,
        decimal? minCapital = null,
        bool onlyActive = false,
        int page = 1,
        int pageSize = 5) =>
        _registry.Search(keyword, industry, minCapital, onlyActive, page, pageSize);

    public IReadOnlyList<Company> FilterByEmployees(int minEmployees, bool onlyActive = true) =>
        _registry.Companies
            .Where(c => (!onlyActive || c.IsActive) && c.ActiveEmployeeCount >= minEmployees)
            .OrderByDescending(c => c.ActiveEmployeeCount)
            .ToList();

    public (int ActiveCount, int TotalEmployees, decimal TotalCapital) GetSummary()
    {
        var activeCompanies = _registry.Companies.Where(c => c.IsActive).ToList();
        return (
            ActiveCount: activeCompanies.Count,
            TotalEmployees: activeCompanies.Sum(c => c.ActiveEmployeeCount),
            TotalCapital: activeCompanies.Sum(c => c.CharterCapital)
        );
    }

    public HashSet<string> GetAllIndustries() => _registry.GetAllIndustries();

    public Dictionary<string, int> CountCompaniesByIndustry() => _registry.CountCompaniesByIndustry();

    public IReadOnlyList<(string CompanyName, Employee Employee)> GetTopPaidEmployees(int top = 3) =>
        _registry.GetTopPaidEmployees(top);

    public IEnumerable<IReportable> GetCombinedReportItems() =>
        _registry.Companies.SelectMany(c => new IReportable[] { c }.Concat(c.Employees));

    public Task SaveAsync(CancellationToken ct = default) =>
        _store.SaveAsync(_registry.Companies, ct);

    public async Task<int> ReloadAsync(CancellationToken ct = default)
    {
        if (!_store.Exists())
        {
            throw new StorageException($"Chua co file du lieu tai: {_store.StorageLocation}");
        }

        var reloaded = await _store.LoadAsync(ct);
        _registry.ReplaceAll(reloaded);
        return reloaded.Count;
    }

    public Task<InspectionResult[]> InspectAllTaxComplianceAsync(CancellationToken ct = default) =>
        _taxInspector.CheckAllParallelAsync(_registry.Companies, ct);

    private void SeedSampleData()
    {
        var companyAbc = new Company(
            name: "Cong ty TNHH ABC",
            taxCode: "0101234567",
            address: "Lo A1, KCN VSIP",
            charterCapital: 50_000_000_000m,
            establishedDate: new DateOnly(2019, 3, 15),
            website: "https://abc.vn",
            lastInspectionAt: DateTime.UtcNow.AddDays(-15),
            isActive: true
        );
        companyAbc.AddEmployee(new FullTimeEmployee("Nguyen Van An", "Giam doc nha may", baseSalary: 35_000_000m, allowance: 5_000_000m, new DateOnly(2019, 4, 1)));
        companyAbc.AddEmployee(new ContractEmployee("Tran Thi Binh", "Chuyen gia QC", hourlyRate: 250_000m, hoursWorked: 96, new DateOnly(2024, 6, 15)));
        var empResigned = new FullTimeEmployee("Le Minh Cuong", "Ky su van hanh", baseSalary: 16_000_000m, allowance: 1_500_000m, new DateOnly(2021, 2, 10));
        empResigned.Deactivate();
        companyAbc.AddEmployee(empResigned);
        companyAbc.AddIndustry("San xuat");
        companyAbc.AddIndustry("FDI");

        var companyXyz = new Company(
            name: "Cong ty CP Dien tu XYZ",
            taxCode: "0107654321",
            address: "Lo B2, KCN VSIP",
            charterCapital: 120_500_000_000m,
            establishedDate: new DateOnly(2022, 8, 1),
            website: null,
            lastInspectionAt: null,
            isActive: true
        );
        companyXyz.AddEmployee(new FullTimeEmployee("Pham Quoc Dung", "Ky su SMT", baseSalary: 18_500_000m, allowance: 2_000_000m, new DateOnly(2022, 9, 1)));
        companyXyz.AddEmployee(new FullTimeEmployee("Hoang Thu Ha", "Ke toan truong", baseSalary: 25_000_000m, allowance: 3_000_000m, new DateOnly(2023, 1, 5)));
        companyXyz.AddEmployee(new ContractEmployee("Do Gia Huy", "Ky su tu dong hoa", hourlyRate: 300_000m, hoursWorked: 80, new DateOnly(2024, 3, 20)));
        companyXyz.AddIndustry("Dien tu");
        companyXyz.AddIndustry("FDI");

        var companyMnp = new Company(
            name: "Cong ty TNHH Co khi MNP",
            taxCode: "0109988776",
            address: "Lo C3, KCN VSIP",
            charterCapital: 15_000_000_000m,
            establishedDate: new DateOnly(2015, 11, 20),
            website: "https://mnp.com.vn",
            lastInspectionAt: new DateTime(2025, 10, 1, 8, 30, 0, DateTimeKind.Utc),
            isActive: false
        );
        companyMnp.AddIndustry("Co khi");
        companyMnp.AddIndustry("San xuat");

        _registry.ReplaceAll([companyAbc, companyXyz, companyMnp]);
    }
}
