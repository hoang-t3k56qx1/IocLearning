using System.Diagnostics;
using IocLearning.Models;
using IocLearning.Services;
using IocLearning.Storage;

// Path.Combine: nối đường dẫn chuẩn đa nền tảng (macOS / Linux / Windows)
string dataFilePath = Path.Combine(Directory.GetCurrentDirectory(), "data", "companies.json");

var registry = new CompanyRegistry();

// ===== NẠP DỮ LIỆU BẤT ĐỒNG BỘ KHI KHỞI ĐỘNG =====
// Top-level statements cho phép dùng `await` trực tiếp (compiler tự tạo async Task Main)
if (File.Exists(dataFilePath))
{
    try
    {
        var loaded = await CompanyJsonStore.LoadFromFileAsync(dataFilePath);
        registry.ReplaceAll(loaded);
        Console.WriteLine($"Da nap {loaded.Count} doanh nghiep tu file: {dataFilePath}");
    }
    catch (StorageException ex)
    {
        Console.WriteLine($"[Canh bao] Khong the doc file JSON ({ex.Message}). Chuyen sang du lieu mau.");
        SeedSampleData(registry);
    }
}
else
{
    SeedSampleData(registry);
    Console.WriteLine("Chua co file JSON -> da khoi tao du lieu mau (chon muc 12 de luu ra file).");
}

// ===== VÒNG LẶP MENU CHÍNH =====
bool running = true;
while (running)
{
    Console.WriteLine("\n=== QUAN LY DOANH NGHIEP KCN ===");
    Console.WriteLine("1. Xem tat ca doanh nghiep");
    Console.WriteLine("2. Tim theo ten");
    Console.WriteLine("3. Loc theo so nhan vien toi thieu");
    Console.WriteLine("4. Tim theo ma so thue (Dictionary O(1))");
    Console.WriteLine("5. Thong ke KCN (LINQ + Tuple)");
    Console.WriteLine("6. Xem danh sach nhan su cua doanh nghiep");
    Console.WriteLine("7. Xuat bao cao tong hop (Interface & Polymorphism)");
    Console.WriteLine("8. Dang ky them doanh nghiep moi (Array + Dictionary.TryAdd)");
    Console.WriteLine("9. Thong ke nganh nghe KCN (LINQ GroupBy)");
    Console.WriteLine("10. Loc nang cao & phan trang (LINQ + Generics PagedResult<T>)");
    Console.WriteLine("11. Top 3 nhan su thu nhap cao nhat KCN (LINQ SelectMany)");
    Console.WriteLine("12. Luu du lieu ra file JSON (async)");
    Console.WriteLine("13. Tai lai du lieu tu file JSON (async)");
    Console.WriteLine("14. Kiem tra tinh trang thue toan KCN (Task.WhenAll + CancellationToken)");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");

    string choice = (Console.ReadLine() ?? "").Trim();
    Console.WriteLine();

    // Bắt ngoại lệ tập trung từ cụ thể -> tổng quát để app không bị crash đột ngột
    try
    {
        switch (choice)
        {
            case "1":
                PrintCompanies(registry.Companies);
                break;

            case "2":
                Console.Write("Nhap ten can tim: ");
                string keyword = (Console.ReadLine() ?? "").Trim();
                var matched = registry.Search(keyword: keyword, page: 1, pageSize: 50);
                PrintCompanies(matched.Items);
                break;

            case "3":
                Console.Write("Nhap so nhan vien toi thieu: ");
                if (int.TryParse(Console.ReadLine(), out int minEmployees) && minEmployees >= 0)
                {
                    var filtered = FilterByEmployees(registry.Companies, minEmployees, onlyActive: true);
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
                if (registry.TryGetByTaxCode(taxCode, out Company? found) && found is not null)
                {
                    PrintCompanyDetail(found);
                }
                else
                {
                    Console.WriteLine($"Khong tim thay doanh nghiep co MST: {taxCode}");
                }
                break;

            case "5":
                var (activeCount, totalEmployees, totalCapital) = GetSummary(registry.Companies);
                Console.WriteLine("=== THONG KE KCN ===");
                Console.WriteLine($"- Tong doanh nghiep: {registry.Companies.Count} (Dang hoat dong: {activeCount})");
                Console.WriteLine($"- Tong nhan su dang lam viec: {totalEmployees:N0}");
                Console.WriteLine($"- Tong von dieu le (dang hoat dong): {totalCapital:N0} VND");
                break;

            case "6":
                Console.Write("Nhap ma so thue de xem nhan su (VD: 0101234567): ");
                string empTaxCode = (Console.ReadLine() ?? "").Trim();
                if (registry.TryGetByTaxCode(empTaxCode, out Company? targetCompany) && targetCompany is not null)
                {
                    PrintEmployees(targetCompany);
                }
                else
                {
                    Console.WriteLine($"Khong tim thay doanh nghiep co MST: {empTaxCode}");
                }
                break;

            case "7":
                IEnumerable<IReportable> reportItems = registry.Companies
                    .SelectMany(c => new IReportable[] { c }.Concat(c.Employees));
                PrintCombinedReport(reportItems);
                break;

            case "8":
                RegisterNewCompany(registry);
                break;

            case "9":
                PrintIndustryStats(registry);
                break;

            case "10":
                RunAdvancedSearch(registry);
                break;

            case "11":
                PrintTopPaidEmployees(registry);
                break;

            case "12":
                await CompanyJsonStore.SaveToFileAsync(dataFilePath, registry.Companies);
                Console.WriteLine($"Da luu {registry.Companies.Count} doanh nghiep ra file: {dataFilePath}");
                break;

            case "13":
                if (!File.Exists(dataFilePath))
                {
                    Console.WriteLine($"Chua co file JSON tai: {dataFilePath}. Hay chon muc 12 de luu truoc.");
                }
                else
                {
                    var reloaded = await CompanyJsonStore.LoadFromFileAsync(dataFilePath);
                    registry.ReplaceAll(reloaded);
                    Console.WriteLine($"Da tai lai {reloaded.Count} doanh nghiep tu file JSON.");
                }
                break;

            case "14":
                await RunParallelTaxInspectionAsync(registry);
                break;

            case "0":
                running = false;
                Console.WriteLine("Tam biet!");
                break;

            default:
                Console.WriteLine("Lua chon khong hop le, vui long chon tu 0 den 14.");
                break;
        }
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("[Da huy tac vu] Qua thoi gian cho (timeout) hoac nguoi dung da huy.");
    }
    catch (StorageException ex)
    {
        Console.WriteLine($"[Loi luu tru JSON] {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"[Loi du lieu dau vao] {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"[Loi nghiep vu] {ex.Message}");
    }
    catch (Exception ex)
    {
        // Catch tổng quát luôn đặt cuối cùng
        Console.WriteLine($"[Loi khong mong muon] {ex.Message}");
    }
}

// ===== CÁC METHOD (LOCAL FUNCTIONS) =====

static async Task RunParallelTaxInspectionAsync(CompanyRegistry registry)
{
    Console.Write("Nhap timeout (ms, VD: 2000 de thanh cong, 400 de test huy): ");
    int timeoutMs = int.TryParse(Console.ReadLine(), out int ms) && ms > 0 ? ms : 2000;

    // `using` đảm bảo CancellationTokenSource được Dispose sạch sau khi thoát hàm
    using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(timeoutMs));

    Console.WriteLine($"Dang kiem tra song song {registry.Companies.Count} doanh nghiep (timeout: {timeoutMs}ms)...");
    var sw = Stopwatch.StartNew();

    InspectionResult[] results = await TaxInspectionSimulator.CheckAllParallelAsync(
        registry.Companies,
        cts.Token
    );

    sw.Stop();
    int sumSequentialMs = results.Sum(r => r.DurationMs);

    Console.WriteLine($"\nHoan thanh trong {sw.ElapsedMilliseconds}ms (neu chay tuan tu se mat ~{sumSequentialMs}ms):");
    foreach (var r in results)
    {
        string icon = r.IsCompliant ? "OK" : "CANH BAO";
        Console.WriteLine($"- [{icon}] {r.CompanyName} ({r.TaxCode}) | {r.Note} ({r.DurationMs}ms)");
    }
}

static void SeedSampleData(CompanyRegistry registry)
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

    registry.TryRegister(companyAbc);
    registry.TryRegister(companyXyz);
    registry.TryRegister(companyMnp);
}

static void RunAdvancedSearch(CompanyRegistry registry)
{
    Console.Write("Tu khoa ten/MST (bo trong de bo qua): ");
    string? keyword = Console.ReadLine();

    Console.Write("Nganh nghe (VD: FDI, Dien tu - bo trong de bo qua): ");
    string? industry = Console.ReadLine();

    Console.Write("Von dieu le toi thieu VND (bo trong de bo qua): ");
    string? rawCapital = Console.ReadLine();
    decimal? minCapital = decimal.TryParse(rawCapital, out decimal parsedCapital) ? parsedCapital : null;

    Console.Write("Chi lay doanh nghiep dang hoat dong? (y/n): ");
    bool onlyActive = (Console.ReadLine() ?? "").Trim().Equals("y", StringComparison.OrdinalIgnoreCase);

    Console.Write("Trang so (mac dinh 1): ");
    int page = int.TryParse(Console.ReadLine(), out int p) ? p : 1;

    Console.Write("So dong/trang (mac dinh 2): ");
    int pageSize = int.TryParse(Console.ReadLine(), out int ps) ? ps : 2;

    PagedResult<Company> result = registry.Search(keyword, industry, minCapital, onlyActive, page, pageSize);

    Console.WriteLine($"\n=== KET QUA LOC (Trang {result.Page}/{Math.Max(1, result.TotalPages)} | Tong: {result.TotalCount}) ===");
    PrintCompanies(result.Items);

    if (result.HasNextPage)
    {
        Console.WriteLine($"(Con trang tiep theo: trang {result.Page + 1})");
    }
}

static void PrintTopPaidEmployees(CompanyRegistry registry)
{
    var topList = registry.GetTopPaidEmployees(top: 3);
    Console.WriteLine("=== TOP 3 NHAN SU THU NHAP CAO NHAT KCN ===");

    int rank = 1;
    foreach (var (companyName, emp) in topList)
    {
        Console.WriteLine($"#{rank}. {emp.FullName} ({emp.Position} - {emp.EmploymentType})");
        Console.WriteLine($"    Doanh nghiep: {companyName} | Thu nhap: {emp.CalculateMonthlyPay():N0} VND/thang");
        rank++;
    }
}

static void RegisterNewCompany(CompanyRegistry registry)
{
    Console.Write("Ten doanh nghiep: ");
    string name = (Console.ReadLine() ?? "").Trim();

    Console.Write("Ma so thue: ");
    string taxCode = (Console.ReadLine() ?? "").Trim();

    Console.Write($"Dia chi (phai thuoc {string.Join(", ", CompanyRegistry.AllowedZones)}): ");
    string address = (Console.ReadLine() ?? "").Trim();

    if (!CompanyRegistry.IsValidZone(address))
    {
        Console.WriteLine("Dia chi khong nam trong phan khu hop le cua KCN!");
        return;
    }

    Console.Write("Von dieu le (VND): ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal capital) || capital <= 0)
    {
        Console.WriteLine("Von dieu le khong hop le!");
        return;
    }

    var newCompany = new Company(name, taxCode, address, capital, DateOnly.FromDateTime(DateTime.Today));

    Console.Write("Nganh nghe (phan cach bang dau phay, VD: Dien tu, FDI): ");
    string rawIndustries = Console.ReadLine() ?? "";
    foreach (string item in rawIndustries.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
    {
        newCompany.AddIndustry(item);
    }

    if (registry.TryRegister(newCompany))
    {
        Console.WriteLine($"Dang ky thanh cong doanh nghiep [{newCompany.Name}]!");
    }
    else
    {
        Console.WriteLine($"That bai: Ma so thue '{taxCode}' da ton tai trong he thong!");
    }
}

static void PrintIndustryStats(CompanyRegistry registry)
{
    HashSet<string> allIndustries = registry.GetAllIndustries();
    Console.WriteLine($"=== NGANH NGHE TRONG KCN ({allIndustries.Count} nganh duy nhat) ===");
    Console.WriteLine($"Danh sach (HashSet): {string.Join(", ", allIndustries)}");

    Console.WriteLine("\nSo luong doanh nghiep theo nganh (LINQ GroupBy):");
    foreach (var pair in registry.CountCompaniesByIndustry().OrderByDescending(x => x.Value))
    {
        Console.WriteLine($"- {pair.Key}: {pair.Value} doanh nghiep");
    }
}

static string ClassifyScale(int employeeCount) => employeeCount switch
{
    < 3 => "Nho",
    < 10 => "Vua",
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
    string scale = ClassifyScale(c.ActiveEmployeeCount);
    int years = CalculateYearsActive(c.EstablishedDate);
    string website = c.Website ?? "Chua cap nhat";
    string inspection = c.LastInspectionAt.HasValue
        ? c.LastInspectionAt.Value.ToLocalTime().ToString("dd/MM/yyyy HH:mm")
        : "Chua kiem tra";
    string industries = c.Industries.Count > 0 ? string.Join(", ", c.Industries) : "Chua phan loai";

    Console.WriteLine($"[{c.Name}] - {status} | Quy mo: {scale}");
    Console.WriteLine($"    ID: {c.Id}");
    Console.WriteLine($"    MST: {c.TaxCode} | Nganh nghe: {industries}");
    Console.WriteLine($"    Nhan su: {c.ActiveEmployeeCount}/{c.EmployeeCount} (dang lam/tong) | Quy luong: {c.TotalMonthlyPayroll:N0} VND/thang");
    Console.WriteLine($"    Von dieu le: {c.CharterCapital:N0} VND | Thanh lap: {c.EstablishedDate:dd/MM/yyyy} ({years} nam)");
    Console.WriteLine($"    Website: {website} | Thanh tra: {inspection}");
}

static void PrintCompanies(IReadOnlyList<Company> list)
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

static void PrintEmployees(Company company)
{
    Console.WriteLine($"=== NHAN SU: {company.Name} (MST: {company.TaxCode}) ===");
    if (company.Employees.Count == 0)
    {
        Console.WriteLine("Chua co nhan su nao.");
        return;
    }

    foreach (var emp in company.Employees)
    {
        string empStatus = emp.IsActive ? "Dang lam" : "Da nghi";
        Console.WriteLine($"- [{emp.EmploymentType}] {emp.FullName} | {emp.Position} | Thu nhap: {emp.CalculateMonthlyPay():N0} VND | Vao lam: {emp.JoinedDate:dd/MM/yyyy} ({empStatus})");
    }

    Console.WriteLine($"Tong quy luong dang hoat dong: {company.TotalMonthlyPayroll:N0} VND/thang");
}

static void PrintCombinedReport(IEnumerable<IReportable> items)
{
    Console.WriteLine("=== BAO CAO TONG HOP IOC KCN ===");
    foreach (var item in items)
    {
        Console.WriteLine(item.GenerateSummaryReport());
    }
}

static List<Company> FilterByEmployees(IReadOnlyList<Company> list, int minEmployees, bool onlyActive = true) =>
    list.Where(c => (!onlyActive || c.IsActive) && c.ActiveEmployeeCount >= minEmployees)
        .OrderByDescending(c => c.ActiveEmployeeCount)
        .ToList();

static (int ActiveCount, int TotalEmployees, decimal TotalCapital) GetSummary(IReadOnlyList<Company> list)
{
    var activeCompanies = list.Where(c => c.IsActive).ToList();
    return (
        ActiveCount: activeCompanies.Count,
        TotalEmployees: activeCompanies.Sum(c => c.ActiveEmployeeCount),
        TotalCapital: activeCompanies.Sum(c => c.CharterCapital)
    );
}
