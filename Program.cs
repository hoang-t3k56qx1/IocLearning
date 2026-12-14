var companies = new List<Company>
{
    new(
        Id: Guid.NewGuid(),
        Name: "Cong ty TNHH ABC",
        TaxCode: "0101234567",
        Address: "Lo A1, KCN VSIP",
        EmployeeCount: 120,
        CharterCapital: 50_000_000_000m,
        EstablishedDate: new DateOnly(2019, 3, 15),
        Website: "https://abc.vn",
        LastInspectionAt: DateTime.UtcNow.AddDays(-15),
        IsActive: true
    ),
    new(
        Id: Guid.NewGuid(),
        Name: "Cong ty CP Dien tu XYZ",
        TaxCode: "0107654321",
        Address: "Lo B2, KCN VSIP",
        EmployeeCount: 250,
        CharterCapital: 120_500_000_000m,
        EstablishedDate: new DateOnly(2022, 8, 1),
        Website: null,
        LastInspectionAt: null,
        IsActive: true
    ),
    new(
        Id: Guid.NewGuid(),
        Name: "Cong ty TNHH Co khi MNP",
        TaxCode: "0109988776",
        Address: "Lo C3, KCN VSIP",
        EmployeeCount: 45,
        CharterCapital: 15_000_000_000m,
        EstablishedDate: new DateOnly(2015, 11, 20),
        Website: "https://mnp.com.vn",
        LastInspectionAt: new DateTime(2025, 10, 1, 8, 30, 0, DateTimeKind.Utc),
        IsActive: false
    )
};

// ===== VÒNG LẶP MENU CHÍNH =====
bool running = true;
while (running)
{
    Console.WriteLine("\n=== QUAN LY DOANH NGHIEP KCN ===");
    Console.WriteLine("1. Xem tat ca doanh nghiep");
    Console.WriteLine("2. Tim theo ten");
    Console.WriteLine("3. Loc theo so nhan vien toi thieu");
    Console.WriteLine("4. Tim theo ma so thue (out)");
    Console.WriteLine("5. Thong ke KCN (Tuple)");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");

    string choice = (Console.ReadLine() ?? "").Trim();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            PrintCompanies(companies);
            break;

        case "2":
            Console.Write("Nhap ten can tim: ");
            string keyword = (Console.ReadLine() ?? "").Trim();
            var matched = SearchByName(companies, keyword);
            PrintCompanies(matched);
            break;

        case "3":
            Console.Write("Nhap so nhan vien toi thieu: ");
            // Dùng TryParse + out để không crash nếu nhập chữ
            if (int.TryParse(Console.ReadLine(), out int minEmployees) && minEmployees >= 0)
            {
                var filtered = FilterByEmployees(companies, minEmployees, onlyActive: true);
                PrintCompanies(filtered);
            }
            else
            {
                Console.WriteLine("Gia tri khong hop le! Vui long nhap so nguyen >= 0.");
            }
            break;

        case "4":
            Console.Write("Nhap ma so thue (VD: 0107654321): ");
            string taxCode = (Console.ReadLine() ?? "").Trim();
            if (TryFindByTaxCode(companies, taxCode, out Company? found) && found is not null)
            {
                PrintCompanyDetail(found);
            }
            else
            {
                Console.WriteLine($"Khong tim thay doanh nghiep co MST: {taxCode}");
            }
            break;

        case "5":
            // Destructuring Tuple trả về từ hàm
            var (activeCount, totalEmployees, totalCapital) = GetSummary(companies);
            Console.WriteLine("=== THONG KE KCN ===");
            Console.WriteLine($"- Tong doanh nghiep: {companies.Count} (Dang hoat dong: {activeCount})");
            Console.WriteLine($"- Tong nhan su (dang hoat dong): {totalEmployees:N0}");
            Console.WriteLine($"- Tong von dieu le (dang hoat dong): {totalCapital:N0} VND");
            break;

        case "0":
            running = false;
            Console.WriteLine("Tam biet!");
            break;

        default:
            Console.WriteLine("Lua chon khong hop le, vui long chon tu 0 den 5.");
            break;
    }
}

// ===== CÁC METHOD (LOCAL FUNCTIONS) =====

// 1. switch expression phân loại quy mô doanh nghiệp
static string ClassifyScale(int employeeCount) => employeeCount switch
{
    < 50 => "Nho",
    < 200 => "Vua",
    _ => "Lon"
};

static int CalculateYearsActive(DateOnly establishedDate)
{
    var today = DateOnly.FromDateTime(DateTime.Today);
    int years = today.Year - establishedDate.Year;
    if (today < establishedDate.AddYears(years))
    {
        years--;
    }
    return years;
}

static void PrintCompanyDetail(Company c)
{
    string status = c.IsActive ? "Dang hoat dong" : "Tam ngung";
    string scale = ClassifyScale(c.EmployeeCount);
    int years = CalculateYearsActive(c.EstablishedDate);
    string website = c.Website ?? "Chua cap nhat";
    string inspection = c.LastInspectionAt.HasValue
        ? c.LastInspectionAt.Value.ToLocalTime().ToString("dd/MM/yyyy HH:mm")
        : "Chua kiem tra";

    Console.WriteLine($"[{c.Name}] - {status} | Quy mo: {scale}");
    Console.WriteLine($"    ID: {c.Id}");
    Console.WriteLine($"    MST: {c.TaxCode} | Nhan su: {c.EmployeeCount}");
    Console.WriteLine($"    Von dieu le: {c.CharterCapital:N0} VND");
    Console.WriteLine($"    Thanh lap: {c.EstablishedDate:dd/MM/yyyy} ({years} nam)");
    Console.WriteLine($"    Website: {website} | Thanh tra: {inspection}");
}

static void PrintCompanies(List<Company> list)
{
    if (list.Count == 0)
    {
        Console.WriteLine("Khong co doanh nghiep nao phu hop.");
        return;
    }

    foreach (var c in list)
    {
        PrintCompanyDetail(c);
    }
}

static List<Company> SearchByName(List<Company> list, string keyword)
{
    var result = new List<Company>();
    foreach (var c in list)
    {
        if (string.IsNullOrWhiteSpace(keyword)
            || c.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
        {
            result.Add(c);
        }
    }
    return result;
}

// 2. Default parameter: onlyActive mặc định là true
static List<Company> FilterByEmployees(List<Company> list, int minEmployees, bool onlyActive = true)
{
    var result = new List<Company>();
    foreach (var c in list)
    {
        if (onlyActive && !c.IsActive) continue;
        if (c.EmployeeCount >= minEmployees)
        {
            result.Add(c);
        }
    }
    return result;
}

// 3. Tham số out: trả về true/false + dữ liệu tìm được qua biến out
static bool TryFindByTaxCode(List<Company> list, string taxCode, out Company? found)
{
    foreach (var c in list)
    {
        if (c.TaxCode.Equals(taxCode, StringComparison.Ordinal))
        {
            found = c;
            return true;
        }
    }

    found = null;
    return false;
}

// 4. Trả về nhiều giá trị bằng Tuple
static (int ActiveCount, int TotalEmployees, decimal TotalCapital) GetSummary(List<Company> list)
{
    int activeCount = 0;
    int totalEmployees = 0;
    decimal totalCapital = 0m;

    foreach (var c in list)
    {
        if (!c.IsActive) continue;
        activeCount++;
        totalEmployees += c.EmployeeCount;
        totalCapital += c.CharterCapital;
    }

    return (activeCount, totalEmployees, totalCapital);
}