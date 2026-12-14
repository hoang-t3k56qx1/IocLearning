using IocLearning.Models;

namespace IocLearning.Services;

public class CompanyRegistry
{
    // 1. ARRAY (T[]): kích thước cố định, nhẹ, truy cập theo chỉ số O(1)
    // Phù hợp cho danh sách cố định ít thay đổi như danh sách phân khu của KCN
    public static readonly string[] AllowedZones = ["Lo A", "Lo B", "Lo C"];

    // 2. LIST<T>: kích thước động, giữ đúng thứ tự thêm vào (giống List<T> trong Dart)
    private readonly List<Company> _companies = [];

    // 3. DICTIONARY<K, V>: tra cứu theo key trong O(1) (tương đương Map<K, V> trong Dart)
    // Dùng TaxCode làm key để vừa tìm nhanh O(1), vừa chặn trùng Mã số thuế
    private readonly Dictionary<string, Company> _companiesByTaxCode = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Company> Companies => _companies;

    // Kiểm tra địa chỉ có nằm trong các phân khu cho phép (Array) hay không
    public static bool IsValidZone(string address)
    {
        foreach (string zone in AllowedZones)
        {
            if (address.Contains(zone, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    // Dùng Dictionary.TryAdd: an toàn hơn dict.Add() (dict.Add() sẽ crash nếu trùng key!)
    public bool TryRegister(Company company)
    {
        ArgumentNullException.ThrowIfNull(company);

        if (!_companiesByTaxCode.TryAdd(company.TaxCode, company))
        {
            // Trả về false nếu MST đã tồn tại trong Dictionary
            return false;
        }

        _companies.Add(company);
        return true;
    }

    // Tra cứu O(1) bằng Dictionary.TryGetValue
    // LƯU Ý QUAN TRỌNG: KHÔNG viết _companiesByTaxCode[taxCode] vì sẽ văng KeyNotFoundException nếu không có!
    public bool TryGetByTaxCode(string taxCode, out Company? company)
    {
        if (string.IsNullOrWhiteSpace(taxCode))
        {
            company = null;
            return false;
        }

        return _companiesByTaxCode.TryGetValue(taxCode.Trim(), out company);
    }

    // 4. HASHSET<T>: gom toàn bộ ngành nghề trên KCN, tự động loại bỏ trùng lặp
    public HashSet<string> GetAllIndustries()
    {
        var allIndustries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var company in _companies)
        {
            // UnionWith: gộp thêm toàn bộ phần tử của tập khác vào HashSet hiện tại
            allIndustries.UnionWith(company.Industries);
        }
        return allIndustries;
    }

    // Ứng dụng Dictionary để đếm số doanh nghiệp theo từng ngành nghề (pattern cực hay gặp ở Backend)
    public Dictionary<string, int> CountCompaniesByIndustry()
    {
        var stats = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var company in _companies)
        {
            foreach (var industry in company.Industries)
            {
                // Nếu đã có key -> lấy số cũ + 1; nếu chưa có -> mặc định 0 + 1
                stats.TryGetValue(industry, out int currentCount);
                stats[industry] = currentCount + 1;
            }
        }

        return stats;
    }
}
