using IocLearning.Models;

namespace IocLearning.Services;

public class CompanyRegistry
{
    public static readonly string[] AllowedZones = ["Lo A", "Lo B", "Lo C"];

    private readonly List<Company> _companies = [];
    private readonly Dictionary<string, Company> _companiesByTaxCode = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Company> Companies => _companies;

    // LINQ .Any() tương đương .any() trong Dart
    public static bool IsValidZone(string address) =>
        AllowedZones.Any(zone => address.Contains(zone, StringComparison.OrdinalIgnoreCase));

    public bool TryRegister(Company company)
    {
        ArgumentNullException.ThrowIfNull(company);

        if (!_companiesByTaxCode.TryAdd(company.TaxCode, company))
            return false;

        _companies.Add(company);
        return true;
    }

    // Dùng khi nạp lại toàn bộ danh sách từ file JSON
    public void ReplaceAll(IEnumerable<Company> companies)
    {
        _companies.Clear();
        _companiesByTaxCode.Clear();

        foreach (var company in companies)
        {
            TryRegister(company);
        }
    }

    public bool TryGetByTaxCode(string taxCode, out Company? company)
    {
        if (string.IsNullOrWhiteSpace(taxCode))
        {
            company = null;
            return false;
        }

        return _companiesByTaxCode.TryGetValue(taxCode.Trim(), out company);
    }

    // GENERIC METHOD với ràng buộc `where T : BaseEntity` (giống `<T extends BaseEntity>` trong Dart)
    // Nhờ ràng buộc này, ta truy cập được `x.Id` trên mọi Entity (Company, Employee...)
    public static T? FindById<T>(IEnumerable<T> items, Guid id) where T : BaseEntity =>
        items.FirstOrDefault(x => x.Id == id);

    // LINQ SelectMany trải phẳng Industries của tất cả Company -> tạo HashSet duy nhất
    public HashSet<string> GetAllIndustries() =>
        _companies
            .SelectMany(c => c.Industries)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    // LINQ SelectMany + GroupBy + ToDictionary thay cho 2 vòng lặp lồng nhau ở Buổi 06
    public Dictionary<string, int> CountCompaniesByIndustry() =>
        _companies
            .SelectMany(c => c.Industries)
            .GroupBy(industry => industry, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.Count(),
                StringComparer.OrdinalIgnoreCase
            );

    // LINQ lọc đa điều kiện + sắp xếp + phân trang trả về Generics PagedResult<Company>
    public PagedResult<Company> Search(
        string? keyword = null,
        string? industry = null,
        decimal? minCapital = null,
        bool onlyActive = false,
        int page = 1,
        int pageSize = 5)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 5;

        // IEnumerable<Company>: Deferred Execution (truy vấn CHƯA chạy ở đây, mới chỉ ghép điều kiện)
        IEnumerable<Company> query = _companies;

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string trimmed = keyword.Trim();
            query = query.Where(c =>
                c.Name.Contains(trimmed, StringComparison.OrdinalIgnoreCase)
                || c.TaxCode.Contains(trimmed, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(industry))
        {
            string trimmedIndustry = industry.Trim();
            query = query.Where(c => c.Industries.Contains(trimmedIndustry));
        }

        if (minCapital.HasValue)
        {
            query = query.Where(c => c.CharterCapital >= minCapital.Value);
        }

        if (onlyActive)
        {
            query = query.Where(c => c.IsActive);
        }

        // Materialize (chốt kết quả) 1 lần bằng .ToList() để tránh duyệt IEnumerable 2 lần (Count + Skip/Take)
        var filtered = query
            .OrderByDescending(c => c.CharterCapital)
            .ThenBy(c => c.Name)
            .ToList();

        var pageItems = filtered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<Company>(pageItems, page, pageSize, filtered.Count);
    }

    // LINQ SelectMany: trải phẳng nhân viên của toàn bộ công ty, giữ kèm tên công ty, lấy top lương cao nhất
    public IReadOnlyList<(string CompanyName, Employee Employee)> GetTopPaidEmployees(int top = 3) =>
        _companies
            .SelectMany(
                company => company.Employees.Where(e => e.IsActive),
                (company, employee) => (CompanyName: company.Name, Employee: employee)
            )
            .OrderByDescending(x => x.Employee.CalculateMonthlyPay())
            .Take(top)
            .ToList();
}
