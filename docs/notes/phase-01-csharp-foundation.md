# Notes Phase 01: C# Nền tảng & Tư duy thiết kế (Tuần 1–2 | Buổi 01–10)

> Kế hoạch tương ứng: [Plan Phase 01](../plan/phase-01-csharp-foundation.md)  
> Quay lại: [Mục lục Docs](../README.md)

---

## Buổi 01 — C# và .NET; SDK, Runtime, project, cấu trúc chương trình
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **C# vs .NET:** C# là ngôn ngữ; `.NET SDK` (`10.0.405`) là bộ công cụ build/run/test; `.NET Runtime` là môi trường thực thi.
  - **Cấu trúc project:** `IocLearning.csproj` cấu hình `TargetFramework` (`net10.0`), `Nullable`, `ImplicitUsings` và package NuGet; `Program.cs` là điểm khởi chạy dùng **Top-level statements**; `obj/` và `bin/` là thư mục build tạm.
  - **Quy tắc Top-level statements (`CS8803`):** Trong file dùng Top-level statements, mọi khai báo kiểu (`record`, `class`, `enum`, `namespace`) bắt buộc nằm **sau toàn bộ câu lệnh thực thi** (ở cuối file), hoặc tách ra file `.cs` riêng. Các file `.cs` cùng project và cùng/không có `namespace` tự nhận diện nhau mà không cần `import`.
  - **`StringComparison` (6 giá trị / 3 nhóm):**
    - `Ordinal` / `OrdinalIgnoreCase`: so sánh mã ký tự thuần, nhanh nhất, không phụ thuộc locale — **ưu tiên dùng cho phần lớn logic Backend** (tìm kiếm, ID, email, token, header).
    - `CurrentCulture` / `CurrentCultureIgnoreCase`: theo ngôn ngữ/vùng miền của máy chạy — dùng khi sắp xếp/hiển thị cho người dùng cuối.
    - `InvariantCulture` / `InvariantCultureIgnoreCase`: theo quy tắc ngôn ngữ trung lập, nhất quán giữa mọi server.
- **So sánh với Flutter / Dart:**
  - `.csproj` ↔ `pubspec.yaml`; `NuGet` ↔ `pub.dev`; `obj/` & `bin/` ↔ `.dart_tool/` & `build/`.
  - `record Company(...)` ↔ model bất biến (`freezed`/data class); string interpolation `$"..."` ↔ `"${...}"`; toán tử `??` giống hệt Dart.
  - Dart khai báo `main()` tường minh nên đặt `class` ở đâu trong file cũng được; C# Top-level statements gói lệnh vào `Main` ngầm nên không được đặt khai báo kiểu xen giữa.
  - Dart hay dùng `.toLowerCase().contains(...)`; C# truyền thẳng `StringComparison` vào `Contains()`, `Equals()`, `StartsWith()` vừa gọn vừa tránh tạo chuỗi phụ.
- **Áp dụng vào IOC/ERP:**
  - Chạy project console `IocLearning` trên .NET 10, tách `record Company` sang `Company.cs`, khởi tạo danh sách 3 doanh nghiệp trong KCN và tìm kiếm theo tên từ bàn phím trong `Program.cs`.
  - Cài đặt bộ extension hỗ trợ C# (`muhammad-sammy.csharp`, `ms-dotnettools.vscode-dotnet-runtime`) và Markdown (`yzhang.markdown-all-in-one`, `shd101wyy.markdown-preview-enhanced`, `bierner.markdown-mermaid`) trên Antigravity IDE.
- **3 điều rút ra / Vấn đề còn vướng:**
  1. **Lỗi `CS8803` với Top-level statements:** Không đặt `record`/`class` ở giữa các câu lệnh trong `Program.cs` — đưa xuống cuối file hoặc tách sang file riêng (nhớ `Cmd + S` lưu file mới tạo).
  2. **Lỗi không `Cmd + Click` nhảy file trên macOS:** Sau khi cài `.NET SDK`, phải **tắt hẳn IDE (`Cmd + Q`) rồi mở lại** để IDE nạp `PATH` mới từ `/etc/paths.d/dotnet`, nếu không Language Server sẽ lỗi `dotnet: command not found`.
  3. **So sánh chuỗi & dữ liệu mẫu:** Nên ưu tiên `StringComparison.OrdinalIgnoreCase` thay vì `.ToLower()`, và đặt `Id` / `TaxCode` khác nhau cho từng doanh nghiệp trong dữ liệu mẫu.

## Buổi 02 — Biến, kiểu dữ liệu, nullable, `string`, `DateTime`
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **Biến & kiểu dữ liệu:** `var` (suy luận kiểu compile-time), `const` (hằng compile-time), `readonly` (chỉ gán 1 lần lúc khởi tạo). Phân biệt **Value types** (`int`, `decimal`, `bool`, `DateTime`, `DateOnly`, `Guid`, `struct`, `enum` — copy giá trị) và **Reference types** (`string`, `class`, `record`, `List<T>` — copy tham chiếu).
  - **`decimal`:** Kiểu số thập phân độ chính xác cao (hậu tố `m`, hỗ trợ dấu `_` phân cách như `50_000_000_000m`), dùng cho **tiền tệ, vốn điều lệ, doanh thu, thuế** để tránh sai số dấu phẩy động của `double`/`float`.
  - **`Guid`:** Định danh duy nhất toàn cục (UUID), khởi tạo bằng `Guid.NewGuid()` — thường dùng làm khóa chính `Id` trong hệ thống Backend/ERP thay cho `int` tự tăng.
  - **Nullable (`<Nullable>enable</Nullable>`):** Tách biệt **Nullable Value Type** (`DateTime?`, `int?` — có `.HasValue`, `.Value`) và **Nullable Reference Type** (`string?` — cảnh báo compile-time). Dùng `??`, `?.`, `string.IsNullOrWhiteSpace(...)` để xử lý an toàn.
  - **`string` & format:** Bất biến (immutable), format trực tiếp trong interpolation như `{CharterCapital:N0}` (phân cách hàng nghìn), `{EstablishedDate:dd/MM/yyyy}`.
  - **`DateOnly` vs `DateTime`:** `DateOnly` chỉ lưu ngày (không giờ/múi giờ), hợp cho ngày thành lập/ngày sinh/ngày hợp đồng; `DateTime` lưu cả ngày + giờ — **quy tắc Backend luôn lưu UTC** (`DateTime.UtcNow`, `DateTimeKind.Utc`) và chuyển `.ToLocalTime()` khi hiển thị.
- **So sánh với Flutter / Dart:**
  - Dart mọi kiểu đều là object; C# tách rõ Value type (stack/copy giá trị) và Reference type (heap/copy tham chiếu).
  - Dart dùng `double` cho số thực; C# có thêm `decimal` chuyên dụng cho tài chính/ERP.
  - Dart có `final` (runtime constant) tương đương `readonly` trong C#; C# cũng hỗ trợ **named arguments** (`Name: "..."`) giống Dart.
  - Toán tử `?.`, `??`, `??=` giống hệt Dart; khác ở chỗ Nullable Value Type trong C# là `Nullable<T>` có `.HasValue`/`.Value`.
- **Áp dụng vào IOC/ERP:**
  - Mở rộng `record Company` trong `Company.cs` với `Guid Id`, `decimal CharterCapital`, `DateOnly EstablishedDate`, `string? Website`, `DateTime? LastInspectionAt`, `bool IsActive`.
  - Khởi tạo 3 doanh nghiệp KCN trong `Program.cs`, tính số năm hoạt động, xử lý các trường nullable (`Website`, `LastInspectionAt`), format tiền tệ/ngày tháng và tính tổng vốn điều lệ của các doanh nghiệp đang hoạt động.
- **3 điều rút ra / Vấn đề còn vướng:**
  1. **Phân biệt `DateOnly` và `DateTime`:** Chỉ cần ngày (ngày thành lập, ngày sinh, ngày ký HĐ) thì dùng `DateOnly` để tránh lỗi lệch múi giờ; khi cần cả ngày + giờ (thời điểm thanh tra, `CreatedAt`, log sự kiện) thì dùng `DateTime` và luôn lưu theo **UTC** (`DateTime.UtcNow`).
  2. **Khi nào dùng `decimal`:** Bất cứ dữ liệu nào liên quan đến **tiền tệ, vốn điều lệ, đơn giá, thuế, công nợ** đều bắt buộc dùng `decimal` (kèm hậu tố `m`) thay vì `double` để đảm bảo chính xác tuyệt đối, không bị sai số làm tròn.
  3. **`Id` có thể dùng `Guid`:** Thay vì `int` tự tăng (dễ đoán số lượng bản ghi, khó gộp dữ liệu phân tán), Backend/ERP rất hay dùng `Guid` (`Guid.NewGuid()`) làm định danh duy nhất cho thực thể như `Company`.

## Buổi 03 — Điều kiện, vòng lặp, method, tham số và giá trị trả về
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **Điều kiện & `switch` expression:** Ngoài `if`/`else` và `switch` statement truyền thống, C# hỗ trợ `switch` expression kèm pattern matching (`< 50 => "Nho"`, `< 200 => "Vua"`, `_ => "Lon"`) rất gọn và bắt buộc xử lý đủ trường hợp.
  - **Vòng lặp:** `for`, `foreach`, `while`, `do-while`; dùng `continue` để bỏ qua phần tử không thỏa điều kiện giúp code phẳng, tránh lồng `if` sâu; dùng `while (running)` cho menu console chạy lặp.
  - **Method & tham số:**
    - **Local function** trong Top-level statements: nên thêm `static` để tránh vô tình phụ thuộc (capture) biến bên ngoài.
    - **Default parameter & Named argument:** `FilterByEmployees(list, min, onlyActive: true)`.
    - **Tham số `out` & pattern `TryXxx`:** Hàm trả về `bool` (thành công/thất bại) kèm dữ liệu qua biến `out` (như `int.TryParse(..., out int x)`, `TryFindByTaxCode(..., out Company? found)`).
    - **Tuple return:** Trả về nhiều giá trị có đặt tên `(int ActiveCount, int TotalEmployees, decimal TotalCapital)` và destructuring bằng `var (a, b, c) = GetSummary(...)`.
- **So sánh với Flutter / Dart:**
  - `switch` expression của C# rất giống Dart 3 `switch` expression (`_ =>` tương đương `_ =>` của Dart).
  - Tuple `(int ActiveCount, ...)` trong C# tương đương Record trong Dart 3.
  - Dart không có tham số `out`: trong Dart dùng `int.tryParse(str)` trả về `int?`, còn C# dùng `int.TryParse(str, out int value)` trả về `bool` + gán giá trị vào `value`.
- **Áp dụng vào IOC/ERP:**
  - Xây dựng menu console chạy lặp trong `Program.cs` với 5 chức năng: xem danh sách (kèm phân loại quy mô), tìm theo tên, lọc theo số nhân viên tối thiểu, tìm theo MST (`out`), và thống kê KCN (`Tuple`).
- **3 điều rút ra / Lỗi dễ sai cho người mới:**
  1. **Dùng `int.Parse()` trực tiếp với input người dùng → crash chương trình:** Người mới hay gọi `int.Parse(Console.ReadLine())`; chỉ cần gõ chữ hoặc Enter trống là văng `FormatException`. **Luôn dùng `int.TryParse(..., out int value)`** cho dữ liệu từ người dùng/bên ngoài.
  2. **Quên gán giá trị cho tham số `out` ở mọi nhánh `return`:** Trong hàm có tham số `out Company? found`, compiler **bắt buộc** phải gán giá trị (kể cả `found = null;` khi không tìm thấy) trước mọi câu lệnh `return`, nếu không sẽ báo lỗi biên dịch.
  3. **Nhầm `switch` statement với `switch` expression & thứ tự điều kiện:**
     - `switch` statement trong C# **bắt buộc có `break` hoặc `return`** ở cuối mỗi `case` có code (không cho fall-through như C/JS).
     - Trong `switch` expression (`< 50`, `< 200`, `_`), **thứ tự rất quan trọng** — phải xếp từ nhỏ/hẹp trước, lớn/rộng sau, và luôn có `_ =>` ở cuối.
     - Ngoài ra, nếu quên `static` trên local function trong `Program.cs`, hàm có thể vô tình dùng nhầm biến toàn cục `companies` thay vì tham số `list` truyền vào.

## Buổi 04 — Class, object, property, constructor, access modifier
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **`class` vs `record`:** `record` dùng cho DTO / dữ liệu bất biến (so sánh theo giá trị); `class` dùng cho Domain Entity có vòng đời và thay đổi trạng thái qua method nghiệp vụ (`Company`, `Employee`).
  - **4 kiểu Property hay gặp:**
    - `{ get; set; }`: đọc/ghi tự do từ bên ngoài.
    - `{ get; private set; }`: bên ngoài chỉ đọc, chỉ code bên trong class mới sửa được → ép mọi thay đổi phải đi qua method nghiệp vụ có validation (ví dụ `UpdateSalary`, `UpdateCharterCapital`).
    - `{ get; }`: chỉ gán được trong constructor (bất biến).
    - `{ get; init; }`: chỉ gán lúc khởi tạo object (`new { ... }`), sau đó không sửa được.
    - **Computed property:** `public int EmployeeCount => _employees.Count;` tự tính theo dữ liệu thật.
  - **Access Modifiers:** `public` (mọi nơi), `private` (chỉ trong class, quy ước đặt tên `_camelCase`), `protected` (trong class và class con), `internal` (trong cùng project — mặc định của `class` nếu không ghi).
  - **Namespace & cấu trúc thư mục:** Dùng file-scoped namespace `namespace IocLearning.Models;` cho các file trong `Models/`, và `using IocLearning.Models;` ở `Program.cs`.
  - **Đóng gói collection:** Giữ `private readonly List<Employee> _employees = [];` bên trong và chỉ expose `public IReadOnlyList<Employee> Employees => _employees;` để bên ngoài không thể gọi `.Clear()` hay `.Add()` bỏ qua rule nghiệp vụ.
- **So sánh với Flutter / Dart:**
  - Dart cần 2 dòng (`double _salary; double get salary => _salary;`), C# gói gọn thành 1 dòng auto-property `public decimal Salary { get; private set; }`.
  - `{ get; }` tương đương `final` trong Dart; computed property `=>` tương đương `getter` trong Dart.
  - Dart chỉ có `public` và `_private` (cấp file); C# phân rõ 4 mức `public`, `private`, `protected`, `internal`.
- **Áp dụng vào IOC/ERP:**
  - Chuyển `Company` từ `record` sang `class` trong `Models/Company.cs` và tạo `Models/Employee.cs` có validation ngay trong constructor (`ArgumentException`, `ArgumentOutOfRangeException`).
  - Gắn quan hệ `Company` quản lý danh sách `Employee` qua `AddEmployee()`, tự tính `ActiveEmployeeCount` và `TotalMonthlyPayroll`; bổ sung menu mục 6 xem danh sách nhân sự theo MST trong `Program.cs`.
- **3 điều rút ra / Lỗi dễ sai cho người mới:**
  1. **Quên dùng `{ get; private set; }` mà để `{ get; set; }` cho mọi property:** Khiến bên ngoài có thể gán dữ liệu sai nghiệp vụ (ví dụ `emp.Salary = -100` hoặc `company.CharterCapital = 0`) mà không đi qua validation.
  2. **Expose trực tiếp `public List<Employee> Employees`:** Bên ngoài sẽ gọi được `company.Employees.Add(...)` hoặc `.Clear()` vượt mặt kiểm tra trong `AddEmployee()`. Luôn giữ `private readonly List<T>` và expose `IReadOnlyList<T>`.
  3. **Quên `public` trước `class` hoặc quên `using` khi tách thư mục `Models/`:** Không ghi `public` thì class mặc định là `internal`; tách vào `namespace IocLearning.Models;` thì file khác cần `using IocLearning.Models;` (và nhớ xóa file `Company.cs` cũ ở thư mục gốc để tránh trùng tên kiểu). 

## Buổi 05 — OOP: encapsulation, inheritance, polymorphism, interface
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **Kế thừa (`:` & `: base(...)`):** Dùng `abstract class BaseEntity` gom các thuộc tính dùng chung (`Id`, `CreatedAtUtc`, `UpdatedAtUtc`, `protected void MarkUpdated()`) cho mọi Entity (`Company`, `Employee`). Một class chỉ kế thừa **1** class cha, gọi constructor cha bằng `: base(...)`.
  - **Đa hình (`abstract`, `virtual`, `override`):**
    - `abstract`: chưa có thân hàm, lớp con **bắt buộc** `override` (`CalculateMonthlyPay()`).
    - `virtual`: có cài đặt mặc định, lớp con **có thể** `override` và gọi lại lớp cha qua `base.Method()` (`GenerateSummaryReport()`).
    - Nhờ đa hình, `Company.TotalMonthlyPayroll` chỉ cần gọi `emp.CalculateMonthlyPay()` cho cả `FullTimeEmployee` lẫn `ContractEmployee` mà không cần `if/else` kiểm tra kiểu.
  - **Interface (`interface I...`):** Quy ước C# đặt tên bắt đầu bằng chữ `I` (`IReportable`). Một class có thể implement nhiều interface cùng lúc (`Company : BaseEntity, IReportable`), giúp viết hàm tổng quát chỉ phụ thuộc vào abstraction (`PrintCombinedReport(IEnumerable<IReportable>)`).
- **So sánh với Flutter / Dart:**
  - Dart dùng `extends` và `implements` riêng biệt; C# dùng chung dấu `:` (class cha đặt trước, các interface đặt sau, phân cách bởi dấu phẩy).
  - Dart gọi `: super(...)`, C# gọi `: base(...)`.
  - Dart cho phép `@override` mọi method mặc định; C# **không cho override mặc định** — lớp cha bắt buộc phải gắn `virtual` hoặc `abstract`, và lớp con dùng từ khóa `override`.
  - Dart không có từ khóa `interface` riêng như C# (`abstract interface class` mới có từ Dart 3); C# dùng `interface` và luôn bắt đầu bằng chữ `I`.
- **Áp dụng vào IOC/ERP:**
  - Tạo `Models/BaseEntity.cs`, `Models/IReportable.cs`, chuyển `Employee` thành `abstract class`, tách `FullTimeEmployee` và `ContractEmployee`.
  - Cho `Company` và `Employee` cùng kế thừa `BaseEntity` và implement `IReportable`; bổ sung menu mục 7 xuất báo cáo tổng hợp từ `List<IReportable>` trong `Program.cs`.
- **3 điều rút ra / Lỗi dễ sai cho người mới:**
  1. **Quên từ khóa `virtual` ở lớp cha khi muốn `override` ở lớp con:** Khác Dart, nếu phương thức lớp cha không gắn `virtual`/`abstract` mà lớp con viết `override` thì compiler sẽ báo lỗi ngay.
  2. **Dùng nhầm `new` hoặc bỏ quên `override`:** Nếu lớp con viết lại method trùng tên lớp cha mà không có `override`, C# sẽ chỉ *che khuất* (method hiding) thay vì đa hình → gọi qua biến kiểu lớp cha (`Employee`) sẽ chạy nhầm hàm của cha thay vì con.
  3. **Khởi tạo trực tiếp `abstract class` (`new Employee(...)`) hoặc quên truyền `: base(...)`:** `abstract class` chỉ để kế thừa; khi lớp cha không có constructor rỗng, constructor lớp con **bắt buộc** gọi `: base(...)`. 

## Buổi 06 — `Array`, `List`, `Dictionary`, `HashSet`
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **`Array` (`T[]`):** Kích thước cố định, nhẹ, truy cập theo index `O(1)` — phù hợp cho danh sách cố định như phân khu KCN (`AllowedZones = ["Lo A", "Lo B", "Lo C"]`).
  - **`List<T>`:** Mảng động thay đổi kích thước, giữ thứ tự thêm vào; tìm kiếm tuần tự `O(n)`.
  - **`Dictionary<TKey, TValue>`:** Lưu cặp key–value, tra cứu & kiểm tra tồn tại trong `O(1)`. Luôn ưu tiên **`TryGetValue(key, out var val)`** và **`TryAdd(key, val)`** để tránh exception.
  - **`HashSet<T>`:** Tập hợp không trùng lặp, kiểm tra `.Contains()` trong `O(1)`, hỗ trợ gộp tập hợp bằng `.UnionWith(...)`; expose chỉ đọc bằng `IReadOnlySet<T>`.
  - **`StringComparer.OrdinalIgnoreCase`:** Truyền vào constructor của `Dictionary` hoặc `HashSet` để key/giá trị dạng chuỗi tự động không phân biệt hoa/thường (`"FDI"` trùng `"fdi"`).
  - **Ôn lại `out`:** Tham số đầu ra giúp hàm trả `bool` (thành công/thất bại) kèm dữ liệu lấy được (`TryGetByTaxCode(taxCode, out Company? company)`).
- **So sánh với Flutter / Dart:**
  - `List<T>` ↔ `List<T>`; `Dictionary<K, V>` ↔ `Map<K, V>`; `HashSet<T>` ↔ `Set<T>`.
  - **Khác biệt lớn:** Truy cập `map[key]` trong Dart trả về `null` nếu thiếu key; trong C#, `dict[key]` sẽ **văng `KeyNotFoundException`** nếu thiếu key → bắt buộc dùng `TryGetValue`.
  - Dart không có `out` parameter; C# dùng `TryXxx(..., out var result)` xuyên suốt chuẩn thư viện .NET.
- **Áp dụng vào IOC/ERP:**
  - Thêm `HashSet<string> _industries` vào `Models/Company.cs` (`IReadOnlySet<string> Industries`, `AddIndustry()`).
  - Tạo `Services/CompanyRegistry.cs` kết hợp cả 4 cấu trúc: `string[] AllowedZones`, `List<Company>`, `Dictionary<string, Company>` (tra cứu MST `O(1)` + chống trùng bằng `TryAdd`), `HashSet<string>` (`GetAllIndustries`) và `Dictionary<string, int>` (`CountCompaniesByIndustry`).
  - Nâng cấp `Program.cs` dùng `CompanyRegistry`, thêm menu mục 8 (đăng ký doanh nghiệp mới) và mục 9 (thống kê ngành nghề).
- **3 điều rút ra / Lỗi dễ sai cho người mới:**
  1. **Dùng `dict[key]` hoặc `dict.Add(key, val)` trực tiếp:** Rất dễ crash (`KeyNotFoundException` khi đọc key không có, `ArgumentException` khi thêm trùng key). Luôn dùng `TryGetValue` và `TryAdd`.
  2. **Quên truyền `StringComparer.OrdinalIgnoreCase` cho `Dictionary`/`HashSet` kiểu `string`:** Mặc định C# phân biệt hoa/thường nên `"FDI"` và `"fdi"` sẽ bị coi là 2 phần tử khác nhau.
  3. **Duyệt `List` để tìm theo `Id`/`TaxCode` khi dữ liệu lớn:** Tìm trong `List` tốn `O(n)`; với các trường tra cứu thường xuyên theo mã duy nhất, nên đánh chỉ mục thêm bằng `Dictionary` để đạt `O(1)`. 

## Buổi 07 — Generics, `IEnumerable`, LINQ
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **Generics (`<T>` & `where T : ...`):** Viết 1 lần dùng cho mọi kiểu (`PagedResult<T>` cho phân trang; `FindById<T>(IEnumerable<T> items, Guid id) where T : BaseEntity` ràng buộc kiểu để truy cập `x.Id`).
  - **`record` vs `class`:** Dùng `record` cho DTO / gói kết quả bất biến (`PagedResult<T>`) để có miễn phí cú pháp gọn, so sánh theo giá trị (`==`), `ToString()` đẹp và toán tử `with`; dùng `class` cho Entity có vòng đời và trạng thái thay đổi (`Company`, `Employee`).
  - **`IEnumerable<T>` & Deferred Execution:** Các toán tử LINQ (`.Where`, `.Select`, `.OrderBy`) **chưa chạy ngay** khi khai báo mà chỉ ghép biểu thức truy vấn; chỉ thực thi khi duyệt `foreach` hoặc chốt bằng `.ToList()`, `.Count()`, `.FirstOrDefault()`.
  - **LINQ thông dụng:** `.Where()` (lọc), `.Select()` (map), `.SelectMany()` (trải phẳng danh sách lồng như toàn bộ `Employee` của mọi `Company`), `.GroupBy()` (nhóm), `.OrderByDescending().ThenBy()`, `.Skip().Take()` (phân trang), `.Count()`, `.Sum()`, `.Any()`, `.FirstOrDefault()`.
- **So sánh với Flutter / Dart:**
  - `IEnumerable<T>` ↔ `Iterable<T>`; `.Where` ↔ `.where`; `.Select` ↔ `.map`; `.SelectMany` ↔ `.expand`; `.Any` ↔ `.any`; `.FirstOrDefault` ↔ `.firstOrNull`.
  - `where T : BaseEntity` ↔ `<T extends BaseEntity>`.
  - `record` + `with` trong C# tương đương `freezed` + `.copyWith()` trong Flutter.
  - `.OrderBy()` của LINQ trả về chuỗi mới đã sắp xếp, **không sửa list gốc** (khác `.sort()` của Dart làm thay đổi list gốc).
- **Áp dụng vào IOC/ERP:**
  - Tạo `Models/PagedResult.cs` (Generics `record PagedResult<T>`).
  - Rút gọn `ActiveEmployeeCount`, `TotalMonthlyPayroll` trong `Models/Company.cs` và `CountCompaniesByIndustry` trong `Services/CompanyRegistry.cs` bằng LINQ.
  - Thêm `Search(...)` lọc đa điều kiện + sắp xếp + phân trang (`PagedResult<Company>`) và `GetTopPaidEmployees(int top)` (`SelectMany`) vào `CompanyRegistry.cs` và menu mục 10, 11 trong `Program.cs`.
- **3 điều rút ra / Lỗi dễ sai cho người mới:**
  1. **Duyệt `IEnumerable<T>` nhiều lần (Multiple enumeration):** Vì Deferred Execution, nếu gọi `query.Count()` rồi lại `query.Skip(...).Take(...)` trên cùng biến `IEnumerable`, truy vấn sẽ chạy lại 2 lần → cần chốt `.ToList()` 1 lần trước khi dùng nhiều lần.
  2. **Dùng `.First()` thay vì `.FirstOrDefault()`:** Nếu không tìm thấy phần tử nào, `.First()` sẽ văng `InvalidOperationException` làm crash chương trình; `.FirstOrDefault()` trả về `null` an toàn hơn.
  3. **Gọi `.ToList()` quá sớm giữa chuỗi LINQ:** Nếu `.ToList()` trước `.Where()`/`.Take()` sẽ cấp phát nhiều danh sách trung gian không cần thiết (và khi sang EF Core sẽ kéo toàn bộ bảng SQL về RAM rồi mới lọc!). Luôn lọc & phân trang xong mới `.ToList()`. 

## Buổi 08 — Exception, file, JSON serialization
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **Exception Handling (`try / catch / finally`):** Bắt ngoại lệ từ **cụ thể nhất → tổng quát nhất** (`StorageException` → `ArgumentException` → `InvalidOperationException` → `Exception`). Tạo Custom Exception (`StorageException`) để tách lỗi kỹ thuật (file/JSON) khỏi lỗi nghiệp vụ. Khi ném lại lỗi trong `catch`, luôn dùng `throw;` (không dùng `throw ex;`).
  - **Thao tác File (`System.IO`):** Dùng `Path.Combine(...)` thay vì nối chuỗi đường dẫn để chạy chuẩn đa nền tảng; dùng `Directory.CreateDirectory(...)`, `File.Exists(...)`, `File.WriteAllText(...)`, `File.ReadAllText(...)`.
  - **JSON Serialization (`System.Text.Json`):**
    - Có sẵn trong .NET, không cần cài package ngoài hay chạy codegen.
    - Tái sử dụng `static readonly JsonSerializerOptions` (`WriteIndented = true`, `PropertyNamingPolicy = JsonNamingPolicy.CamelCase`, `PropertyNameCaseInsensitive = true`).
  - **Bản chất DTO (Data Transfer Object):** Đối tượng chứa dữ liệu thuần (thường viết bằng `record`) dùng ở ranh giới bên ngoài (API Request/Response, JSON, File) để **tránh lộ trực tiếp Domain Entity** — giúp chỉ lấy đúng trường cần thiết (bảo mật, chống Over-posting), tách rời API/JSON khỏi cấu trúc DB, và gom dữ liệu linh hoạt.
- **So sánh với Flutter / Dart:**
  - C# `catch (JsonException ex)` ↔ Dart `on FormatException catch (e)`.
  - `JsonSerializer.Serialize` / `Deserialize<T>` ↔ `jsonEncode` / `jsonDecode` + `fromJson` (C# tự map thẳng không cần `build_runner`).
  - `JsonNamingPolicy.CamelCase` giúp Backend C# (`PascalCase`) xuất JSON `"taxCode"`, `"charterCapital"` khớp chuẩn với model Dart/Flutter.
- **Áp dụng vào IOC/ERP:**
  - Tạo `Storage/CompanyJsonStore.cs` chứa `StorageException`, DTO `CompanyDto` / `EmployeeDto` (hỗ trợ cả `FullTimeEmployee` và `ContractEmployee`), và `SaveToFile` / `LoadFromFile`.
  - Thêm `ReplaceAll(...)` vào `Services/CompanyRegistry.cs`; nâng cấp `Program.cs` tự nạp `data/companies.json` khi khởi động, bọc menu bằng `try / catch` tập trung, và thêm mục 12 (lưu JSON) & 13 (tải lại JSON).
- **3 điều rút ra / Lỗi dễ sai cho người mới:**
  1. **Tạo `new JsonSerializerOptions()` bên trong mỗi lần gọi Serialize/Deserialize:** Gây tốn CPU/RAM do phải dựng lại metadata cache mỗi lần. Luôn khai báo `static readonly JsonSerializerOptions` dùng chung.
  2. **Dùng `throw ex;` thay vì `throw;` trong khối `catch`:** `throw ex;` làm reset stack trace, mất dấu dòng code gốc gây lỗi khi debug production.
  3. **Serialize trực tiếp Entity có `{ get; private set; }` / `abstract class`:** Dễ lỗi khi deserialize lại hoặc làm lộ trường nhạy cảm. Nên map Entity ↔ DTO (`record`) ở lớp Storage/API. 

## Buổi 09 — `async`/`await`, `Task`, `CancellationToken`
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **`Task` / `Task<T>` & hậu tố `Async`:** Mọi hàm bất đồng bộ trả về `Task` (không có giá trị) hoặc `Task<T>` (có giá trị) và kết thúc bằng `Async` (`SaveToFileAsync`, `LoadFromFileAsync`, `CheckAllParallelAsync`). Top-level statements trong `Program.cs` cho phép dùng `await` trực tiếp.
  - **`Task.WhenAll(...)`:** Chạy nhiều tác vụ I/O song song cùng lúc thay vì chờ tuần tự → giảm tổng thời gian từ tổng các tác vụ xuống bằng tác vụ chậm nhất.
  - **`CancellationToken` & `CancellationTokenSource`:** Cơ chế chuẩn của .NET để hủy tác vụ đang chạy hoặc đặt timeout (`using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(ms));`). Truyền `CancellationToken ct = default` xuyên suốt xuống `File.ReadAllTextAsync(..., ct)`, `Task.Delay(..., ct)`. Khi hủy sẽ ném `OperationCanceledException`.
- **So sánh với Flutter / Dart:**
  - `Task` ↔ `Future<void>`; `Task<T>` ↔ `Future<T>`; `Task.WhenAll(...)` ↔ `Future.wait([...])`; `Task.Delay(...)` ↔ `Future.delayed(...)`.
  - Dart không có `CancellationToken` tích hợp sẵn khắp SDK; trong .NET/ASP.NET Core, `CancellationToken` là tiêu chuẩn bắt buộc để hủy DB query / HTTP call khi client ngắt kết nối hoặc quá timeout.
- **Áp dụng vào IOC/ERP:**
  - Nâng cấp `Storage/CompanyJsonStore.cs` sang `SaveToFileAsync` / `LoadFromFileAsync` hỗ trợ `CancellationToken`.
  - Tạo `Services/TaxInspectionSimulator.cs` mô phỏng kiểm tra thuế/môi trường song song toàn KCN bằng `Task.WhenAll`, đo thời gian với `Stopwatch` và kiểm thử timeout trong menu mục 14 của `Program.cs`.
- **3 điều rút ra / Lỗi dễ sai cho người mới:**
  1. **Viết `async void` thay vì `async Task`:** Ngoại lệ xảy ra trong `async void` không thể `try/catch` được và sẽ làm crash toàn bộ tiến trình. Luôn dùng `async Task` (chỉ trừ event handler UI).
  2. **Gọi `.Result` hoặc `.Wait()` để ép đồng bộ trên `Task`:** Dễ gây deadlock và làm nghẽn Thread Pool trên ASP.NET Core server. Luôn `await` xuyên suốt (*async all the way*).
  3. **Bọc nhầm `OperationCanceledException` vào `catch (Exception)` hoặc quên `using` cho `CancellationTokenSource`:** Nên để `OperationCanceledException` thoát riêng (`throw;`) để phân biệt "hủy có chủ đích/timeout" với "lỗi hệ thống", và luôn dùng `using var cts = ...` để giải phóng timer bên trong. 

## Buổi 10 — SOLID, interface, Dependency Injection
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **5 nguyên lý SOLID thực chiến:**
    - **S (Single Responsibility):** Mỗi class làm đúng 1 vai trò (`JsonCompanyStore` lưu file, `CompanyService` xử lý nghiệp vụ, `Program.cs` lắp ghép & hiển thị Console).
    - **O (Open/Closed):** Muốn thay đổi cơ chế lưu trữ (JSON → PostgreSQL/EF Core) chỉ cần thêm class mới implement `ICompanyStore` mà không sửa `CompanyService`.
    - **L (Liskov Substitution):** `FullTimeEmployee` / `ContractEmployee` thay thế được cho `Employee` mà không làm vỡ logic `TotalMonthlyPayroll`.
    - **I (Interface Segregation):** Tách nhỏ interface theo đúng chức năng (`ICompanyStore`, `ITaxInspector`, `ICompanyService`).
    - **D (Dependency Inversion):** Tầng nghiệp vụ (`CompanyService`) chỉ phụ thuộc vào abstraction (`interface`), không phụ thuộc trực tiếp vào class cài đặt cụ thể.
  - **Dependency Injection (DI) & Composition Root:**
    - Tiêm dependency qua **Constructor Injection** (`CompanyService(ICompanyStore store, ITaxInspector taxInspector)`) và tận dụng C# 12 **Primary Constructor** (`JsonCompanyStore(string filePath)`).
    - **Composition Root (`Program.cs`):** Nơi duy nhất `new` các class cụ thể và lắp ghép vào nhau.
    - 3 vòng đời DI trong ASP.NET Core (chuẩn bị cho Phase 02): `Singleton` (1 instance suốt đời app), `Scoped` (1 instance / HTTP request), `Transient` (tạo mới mỗi lần inject).
- **So sánh với Flutter / Dart:**
  - Constructor Injection + DI Container trong .NET tương đương `get_it` / `Riverpod` trong Flutter, nhưng được tích hợp sẵn trong lõi ASP.NET Core (`builder.Services.AddScoped<I, Impl>()`).
  - Primary Constructor `class JsonCompanyStore(string filePath)` gần giống `JsonCompanyStore(this.filePath)` trong Dart.
- **Áp dụng vào IOC/ERP:**
  - Tạo thư mục `Abstractions/` (`ICompanyStore`, `ITaxInspector`, `ICompanyService`) và `Models/InspectionResult.cs`.
  - Refactor `CompanyJsonStore` & `TaxInspectionSimulator` từ `static class` sang `JsonCompanyStore : ICompanyStore` và `SimulatedTaxInspector : ITaxInspector`.
  - Tạo `Services/CompanyService.cs` nhận `ICompanyStore` & `ITaxInspector` qua constructor; dọn gọn `Program.cs` thành Composition Root + Console UI chỉ gọi qua `ICompanyService`.
- **3 điều rút ra / Lỗi dễ sai cho người mới:**
  1. **Lạm dụng `static class` cho tầng Service/Storage:** `static class` không thể implement `interface`, không thể tiêm qua DI và rất khó viết Unit Test (không mock được). Chỉ dùng `static` cho helper thuần không có trạng thái/I/O.
  2. **Tự `new` dependency bên trong Service (`new JsonCompanyStore(...)`):** Tạo sự phụ thuộc cứng (*tight coupling*), sau này đổi từ JSON sang Database phải sửa khắp nơi. Luôn nhận `interface` qua constructor.
  3. **Tạo 1 interface "khổng lồ" ôm mọi thứ:** Vi phạm nguyên lý I (Interface Segregation). Hãy tách nhỏ theo vai trò (`ICompanyStore` riêng, `ITaxInspector` riêng, `ICompanyService` riêng) để mỗi class chỉ phải implement đúng phần mình cần. 
