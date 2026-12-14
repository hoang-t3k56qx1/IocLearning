using IocLearning.Models;

// ===== KHỞI TẠO DỮ LIỆU MẪU =====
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
// Thêm cả nhân viên chính thức (FullTimeEmployee) và hợp đồng (ContractEmployee)
companyAbc.AddEmployee(new FullTimeEmployee("Nguyen Van An", "Giam doc nha may", baseSalary: 35_000_000m, allowance: 5_000_000m, new DateOnly(2019, 4, 1)));
companyAbc.AddEmployee(new ContractEmployee("Tran Thi Binh", "Chuyen gia QC", hourlyRate: 250_000m, hoursWorked: 96, new DateOnly(2024, 6, 15)));

var empResigned = new FullTimeEmployee("Le Minh Cuong", "Ky su van hanh", baseSalary: 16_000_000m, allowance: 1_500_000m, new DateOnly(2021, 2, 10));
empResigned.Deactivate();
companyAbc.AddEmployee(empResigned);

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

var companies = new List<Company> { companyAbc, companyXyz, companyMnp };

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
    Console.WriteLine("6. Xem danh sach nhan su cua doanh nghiep");
    Console.WriteLine("7. Xuat bao cao tong hop (Interface & Polymorphism)");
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
            var (activeCount, totalEmployees, totalCapital) = GetSummary(companies);
            Console.WriteLine("=== THONG KE KCN ===");
            Console.WriteLine($"- Tong doanh nghiep: {companies.Count} (Dang hoat dong: {activeCount})");
            Console.WriteLine($"- Tong nhan su dang lam viec: {totalEmployees:N0}");
            Console.WriteLine($"- Tong von dieu le (dang hoat dong): {totalCapital:N0} VND");
            break;

        case "6":
            Console.Write("Nhap ma so thue de xem nhan su (VD: 0101234567): ");
            string empTaxCode = (Console.ReadLine() ?? "").Trim();
            if (TryFindByTaxCode(companies, empTaxCode, out Company? targetCompany) && targetCompany is not null)
            {
                PrintEmployees(targetCompany);
            }
            else
            {
                Console.WriteLine($"Khong tim thay doanh nghiep co MST: {empTaxCode}");
            }
            break;

        case "7":
            // Sức mạnh của Interface: gom cả Company lẫn Employee vào cùng 1 List<IReportable>
            var reportItems = new List<IReportable>();
            foreach (var c in companies)
            {
                reportItems.Add(c);
                reportItems.AddRange(c.Employees);
            }
            PrintCombinedReport(reportItems);
            break;

        case "0":
            running = false;
            Console.WriteLine("Tam biet!");
            break;

        default:
            Console.WriteLine("Lua chon khong hop le, vui long chon tu 0 den 7.");
            break;
    }
}

// ===== CÁC METHOD (LOCAL FUNCTIONS) =====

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

    Console.WriteLine($"[{c.Name}] - {status} | Quy mo: {scale}");
    Console.WriteLine($"    ID: {c.Id}");
    Console.WriteLine($"    MST: {c.TaxCode} | Nhan su: {c.ActiveEmployeeCount}/{c.EmployeeCount} (dang lam/tong)");
    Console.WriteLine($"    Quy luong/thang: {c.TotalMonthlyPayroll:N0} VND | Von dieu le: {c.CharterCapital:N0} VND");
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

// Hàm chỉ phụ thuộc vào interface IReportable — không cần biết đối tượng thật là Company hay Employee
static void PrintCombinedReport(IEnumerable<IReportable> items)
{
    Console.WriteLine("=== BAO CAO TONG HOP IOC KCN ===");
    foreach (var item in items)
    {
        Console.WriteLine(item.GenerateSummaryReport());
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

static List<Company> FilterByEmployees(List<Company> list, int minEmployees, bool onlyActive = true)
{
    var result = new List<Company>();
    foreach (var c in list)
    {
        if (onlyActive && !c.IsActive) continue;
        if (c.ActiveEmployeeCount >= minEmployees)
        {
            result.Add(c);
        }
    }
    return result;
}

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

static (int ActiveCount, int TotalEmployees, decimal TotalCapital) GetSummary(List<Company> list)
{
    int activeCount = 0;
    int totalEmployees = 0;
    decimal totalCapital = 0m;

    foreach (var c in list)
    {
        if (!c.IsActive) continue;
        activeCount++;
        totalEmployees += c.ActiveEmployeeCount;
        totalCapital += c.CharterCapital;
    }

    return (activeCount, totalEmployees, totalCapital);
}
