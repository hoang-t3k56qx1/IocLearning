# Tổng hợp Lý thuyết & Kiến trúc Phase 01–02 (Buổi 01–20)

> Tài liệu ôn tập tổng hợp theo chuyên đề trước khi bước sang **Phase 03 (Database, SQL & EF Core)**.  
> Quay lại: [Mục lục Docs](../README.md) | [Notes Phase 01](phase-01-csharp-foundation.md) | [Notes Phase 02](phase-02-aspnet-webapi.md) | [Từ khóa C#](csharp-keywords-cheatsheet.md)

---

## Phần 1 — Nền tảng C# & .NET (Buổi 01–03)

### 1.1. Kiến trúc hệ sinh thái .NET (So với Flutter/Dart)
| Khái niệm .NET / C# | Tương đương ở Flutter / Dart | Vai trò |
| :--- | :--- | :--- |
| `.NET SDK` / `.NET Runtime` | `Flutter SDK` / `Dart VM` | Bộ công cụ build/run (`dotnet`) & môi trường thực thi |
| `.csproj` / `.slnx` | `pubspec.yaml` / workspace | Khai báo target (`net10.0`), NuGet packages, cấu trúc solution |
| `NuGet` | `pub.dev` | Kho thư viện bên thứ ba |
| `bin/` & `obj/` | `build/` & `.dart_tool/` | Thư mục biên dịch tạm (không commit Git) |
| `Program.cs` (Top-level statements) | `main()` | Điểm khởi chạy; mọi `class`/`record` nếu đặt cùng file phải nằm **cuối file** (`CS8803`) |

### 1.2. Kiểu dữ liệu cốt lõi cho Backend IOC/ERP
- **Value Types** (copy giá trị): `int`, `decimal`, `bool`, `DateTime`, `DateOnly`, `Guid`, `struct`, `enum`.
- **Reference Types** (copy tham chiếu): `string`, `class`, `record`, `List<T>`, `Dictionary<K, V>`.
- **4 quy tắc chọn kiểu bắt buộc trong ERP:**
  1. **Tiền tệ / Vốn / Lương / Thuế:** luôn dùng **`decimal`** (hậu tố `m`, VD: `15_000_000_000m`), tuyệt đối không dùng `double`/`float` để tránh sai số làm tròn.
  2. **Khóa chính `Id`:** dùng **`Guid`** (`Guid.NewGuid()`) để tránh lộ tổng số bản ghi và dễ đồng bộ dữ liệu phân tán.
  3. **Ngày vs Thời điểm:** chỉ cần ngày (ngày thành lập, ngày sinh) dùng **`DateOnly`**; cần cả ngày + giờ (thời điểm tạo, thanh tra, log) dùng **`DateTime` theo chuẩn UTC** (`DateTime.UtcNow`).
  4. **So sánh chuỗi:** luôn truyền `StringComparison.OrdinalIgnoreCase` thay vì `.ToLower()` (nhanh hơn, không cấp phát chuỗi phụ, không lệ thuộc locale).

### 1.3. Từ khóa C# hiện đại hay gặp trong `Ioc.Api`
| Từ khóa | Ý nghĩa | Tương đương Dart |
| :--- | :--- | :--- |
| `sealed` | Cấm class/record khác kế thừa; giúp JIT tối ưu hiệu năng | `final class` (Dart 3) |
| `record` | Kiểu bất biến cho DTO: tự có so sánh theo giá trị, `ToString()`, toán tử `with` | `@freezed` + `Equatable` |
| `init` | Chỉ được gán lúc khởi tạo `{ Id = ... }`, sau đó khóa chỉ đọc | `final` field |
| `abstract` | Lớp khuôn cha, không thể `new` trực tiếp (`ApiControllerBase`, `BaseEntity`) | `abstract class` |
| `readonly` / `const` | `const`: hằng compile-time; `readonly`: gán 1 lần trong constructor | `const` / `final` |
| Primary Constructor | `class CompaniesController(ICompanyService service)` — gọn, bỏ boilerplate | `Foo(this.service)` |
| `out` & `TryXxx` | `int.TryParse(s, out int x)`, `dict.TryGetValue(k, out var v)` — không crash | `tryParse` trả về `T?` |
| `switch` expression | `x switch { < 50 => "Nhỏ", _ => "Lớn" }` — ngắn gọn, ép đủ nhánh | Dart 3 `switch` expression |
| `is null` / `is not null` | Kiểm tra null chuẩn C# hiện đại (an toàn hơn `== null`) | `== null` / `!= null` |

---

## Phần 2 — OOP, SOLID & Thiết kế mô hình (Buổi 04–05, 10, 13)

### 2.1. Đóng gói (`Encapsulation`), Kế thừa & Đa hình
- **Property Access:** dùng `{ get; private set; }` cho thuộc tính nghiệp vụ để ép mọi thay đổi phải đi qua method có kiểm tra (VD: `UpdateCharterCapital`, `Suspend`).
- **Đóng gói Collection:** giữ `private readonly List<Employee> _employees = [];` và chỉ expose `IReadOnlyList<Employee>` (không bao giờ expose `public List<T>`).
- **Kế thừa & Đa hình:** C# dùng `:` cho cả kế thừa class cha (tối đa 1) lẫn implement nhiều interface (`Company : BaseEntity, IReportable`). Khác Dart, lớp cha **phải** gắn `virtual` hoặc `abstract` thì lớp con mới được `override`.

### 2.2. Entity vs DTO (Nguyên tắc vàng của IOC/ERP)
| Tiêu chí | Domain Entity (`CompanyEntity`) | Request / Response DTO (`CreateCompanyRequest`, `CompanyDetailResponse`) |
| :--- | :--- | :--- |
| Kiểu khai báo | `class` (có vòng đời, thay đổi trạng thái) | `sealed record` (dữ liệu thuần bất biến) |
| Mục đích | Lưu trữ & xử lý nghiệp vụ nội bộ | Hợp đồng trao đổi JSON giữa Client và API |
| Bảo mật | Có thể chứa trường nhạy cảm (`InternalAuditNote`, `PasswordHash`) | Chỉ expose đúng trường client được phép thấy/gửi |
| Chống Over-Posting | Không nhận trực tiếp từ `[FromBody]` | `UpdateCompanyRequest` cố tình bỏ `TaxCode`, `EstablishedDate` |
| Ánh xạ | — | Extension methods tường minh trong `CompanyMappings.cs` (`ToSummaryResponse`, `ToDetailResponse`) |

### 2.3. 5 nguyên lý SOLID áp dụng trực tiếp vào dự án
1. **S — Single Responsibility:** Controller chỉ lo HTTP; Service chỉ lo nghiệp vụ; Repository chỉ lo lưu trữ; Middleware chỉ lo log/trace/lỗi.
2. **O — Open/Closed:** Phase 03 đổi lưu JSON sang PostgreSQL/EF Core chỉ cần thêm `EfCoreCompanyRepository : ICompanyRepository`, **không sửa** `CompanyService` hay `CompaniesController`.
3. **L — Liskov Substitution:** `FullTimeEmployee` / `ContractEmployee` thay thế được cho `Employee` mà không vỡ `TotalMonthlyPayroll`.
4. **I — Interface Segregation:** Tách nhỏ interface theo đúng vai trò (`ICompanyRepository`, `ICompanyService`, `ITaxInspector`).
5. **D — Dependency Inversion:** Lớp trên phụ thuộc vào `interface`, không tự `new` lớp cụ thể bên trong.

---

## Phần 3 — Collections, Generics, LINQ & Bất đồng bộ (Buổi 06–09)

### 3.1. Chọn đúng Cấu trúc dữ liệu
- `T[]` (**Array**): kích thước cố định, nhẹ.
- `List<T>`: danh sách động theo thứ tự, tìm kiếm tuần tự $O(n)$.
- `Dictionary<TKey, TValue>`: tra cứu theo khóa duy nhất $O(1)$ — luôn dùng `TryGetValue` & `TryAdd` (không dùng `dict[key]` trực tiếp vì sẽ ném `KeyNotFoundException`).
- `HashSet<T>`: tập hợp không trùng lặp, kiểm tra `.Contains()` $O(1)$ (dùng cho `Industries`, `AllowedSortFields`).
- **Luôn truyền `StringComparer.OrdinalIgnoreCase`** khi key/phần tử là `string`.

### 3.2. Generics & LINQ
- **Generics (`<T>`):** viết 1 lần dùng cho mọi kiểu — tiêu biểu là `ApiResponse<T>`, `ServiceResult<T>`, `PagedResult<T>`.
- **Deferred Execution (Thực thi trì hoãn):** `.Where()`, `.Select()`, `.OrderBy()` chưa chạy ngay khi gọi; chỉ chạy khi `foreach` hoặc chốt bằng `.ToList()`, `.Count()`, `.FirstOrDefault()`.
- **Quy tắc hiệu năng LINQ:**
  - Luôn lọc & cắt trang (`.Where().OrderBy().Skip().Take()`) xong mới `.ToList()`.
  - Không duyệt 1 `IEnumerable<T>` nhiều lần (chốt `.ToList()` nếu vừa cần `Count` vừa cần lấy phần tử).
  - Luôn dùng `.FirstOrDefault()` thay vì `.First()` để tránh crash khi rỗng.

### 3.3. Bất đồng bộ & An toàn đa luồng trên Web API
- **Async all the way:** luôn dùng `async Task` / `async Task<T>` + `await`; **cấm** `async void` và **cấm** `.Result` / `.Wait()` (gây deadlock & nghẽn Thread Pool).
- **`Task.WhenAll(...)`:** chạy nhiều tác vụ I/O song song (tương đương `Future.wait` của Dart).
- **`CancellationToken ct = default`:** truyền xuyên suốt từ Controller → Service → Repository để tự hủy truy vấn khi client ngắt kết nối hoặc timeout.
- **Thread-safety trên Singleton:** Web API xử lý nhiều request đồng thời → `JsonCompanyRepository` dùng `SemaphoreSlim(1, 1)` (`WaitAsync` / `Release` trong `try/finally`) kết hợp ghi nguyên tử (`.tmp` → `File.Move`).

---

## Phần 4 — Kiến trúc ASP.NET Core Web API (`Ioc.Api`) (Buổi 12, 14–15)

### 4.1. Cấu trúc 2 giai đoạn của `Program.cs`
1. **Trước `builder.Build()` (Đăng ký dịch vụ vào DI Container):**
   - `AddControllers().AddJsonOptions(...)` (JSON `camelCase`, `JsonStringEnumConverter`)
   - `Configure<ApiBehaviorOptions>(...)` (`InvalidModelStateResponseFactory` → chuẩn hóa lỗi validation sang `ApiResponse` + `camelCase` keys)
   - `AddExceptionHandler<GlobalExceptionHandler>()` + `AddProblemDetails()`
   - `AddIocApplicationServices(builder.Configuration)` (Options Pattern + Repository + Service)
   - `AddIocApiVersioning()` (`Asp.Versioning` + `OpenAPI` theo từng version)
2. **Sau `builder.Build()` (Thứ tự HTTP Middleware Pipeline — mô hình củ hành):**
   ```text
   HTTP Request
     ↓
   1. CorrelationIdMiddleware   (đọc/sinh X-Correlation-Id -> gán TraceIdentifier)
     ↓
   2. RequestLoggingMiddleware  (Stopwatch -> log Method/Path/Status/ElapsedMs)
     ↓
   3. UseExceptionHandler()     (GlobalExceptionHandler bắt mọi exception -> ApiResponse)
     ↓
   4. UseIocOpenApi()           (/openapi/v1.json & /swagger — chỉ chạy ở Development)
     ↓
   5. UseAuthorization()        (kiểm tra quyền — mở rộng ở Phase 04)
     ↓
   6. MapControllers()          (Routing -> Model Binding -> Validation -> Action)
   ```

### 4.2. 3 vòng đời Dependency Injection (DI Lifetimes)
| Vòng đời | Thời gian sống | Dùng cho gì trong `Ioc.Api` |
| :--- | :--- | :--- |
| **`Singleton`** | 1 instance suốt đời server | `JsonCompanyRepository` (giữ `SemaphoreSlim` & cache dùng chung) |
| **`Scoped`** | 1 instance / mỗi HTTP request | `CompanyService` (và `DbContext` của EF Core ở Phase 03) |
| **`Transient`** | Tạo mới mỗi lần inject | Helper/Validator nhẹ không giữ trạng thái |

> **Quy tắc cấm vi phạm (Captive Dependency):** `Scoped` được tiêm `Singleton`, nhưng **cấm** `Singleton` tiêm `Scoped`!

### 4.3. Options Pattern & Kiến trúc 3 lớp
- **Options Pattern:** `appsettings.json` bị ghi đè tự động theo môi trường bởi `appsettings.Development.json` → ánh xạ vào `IocApiOptions` qua `IOptions<IocApiOptions>`.
- **Luồng phân lớp sạch:**
  - **Thin Controller** (`CompaniesController` kế thừa `ApiControllerBase`): 2–4 dòng/action, nhận request → gọi `ICompanyService` → `FromServiceResult(result)`.
  - **Service Layer** (`CompanyService`): chứa toàn bộ nghiệp vụ, trả về `ServiceResult<T>` (tách khỏi HTTP để dễ Unit Test).
  - **Repository Layer** (`JsonCompanyRepository`): chỉ đọc/ghi dữ liệu bền vững.

---

## Phần 5 — Thiết kế API Chuẩn Production (Buổi 11, 13, 16–20)

### 5.1. REST, HTTP Status Code & `ApiResponse<T>`
- **Chuẩn Envelope thống nhất cho mọi endpoint:**
  ```json
  {
    "success": true,
    "code": "SUCCESS",
    "message": "Lấy chi tiết doanh nghiệp thành công.",
    "data": { ... },
    "errors": null,
    "traceId": "40ab72e6c1554ad29090b62db1b387a7"
  }
  ```
- **Cách client (Flutter) xử lý khi `success == false`:**
  - Rẽ nhánh logic theo `code` (`VALIDATION_ERROR`, `COMPANY_NOT_FOUND`, `TAX_CODE_ALREADY_EXISTS`, `COMPANY_INACTIVE`, `INTERNAL_SERVER_ERROR`).
  - Hiện thông báo chung ngay bằng `message` (kể cả lỗi validation, `message` tự lấy câu lỗi đầu tiên).
  - Nếu là màn hình form dài, đọc thêm `errors` (`camelCase` theo từng field) để tô đỏ đúng ô input.
- **HTTP Status Code chuẩn REST:** `200 OK`, `201 Created` (kèm header `Location`), `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `409 Conflict`, `422 Unprocessable Entity`, `499 Client Closed Request`, `500 Internal Server Error`.

### 5.2. Model Binding & 2 tầng Validation
- **4 nguồn Model Binding:** `[FromRoute]` (`{id:guid}`), `[FromQuery]` (`CompanyQueryRequest`), `[FromBody]` (`Create`/`Update`), `[FromHeader]` (`X-Client-Platform`).
- **Tầng 1 — Input Validation (tự động trước khi vào Action):**
  - Data Annotations: `[Required]`, `[StringLength]`, `[RegularExpression(@"^\d{10}(-\d{3})?$")]`, `[Range(typeof(decimal), ...)]`, `[Url]`.
  - Custom `ValidationAttribute`: `[NotInFutureDate]` (tái sử dụng nhiều nơi).
  - `IValidatableObject`: kiểm tra danh sách (`Industries <= 10`) & liên trường (`MinCapital <= MaxCapital`, whitelist `SortBy`/`SortDir`).
- **Tầng 2 — Business Validation (trong `CompanyService`):** kiểm tra trùng `TaxCode` trong kho dữ liệu → `409 Conflict`.

### 5.3. Global Exception Handling (`IExceptionHandler`)
- Mọi exception chưa xử lý đều đi qua `GlobalExceptionHandler.TryHandleAsync(...)`:
  - `AppException` (`NotFoundException`, `ConflictException`, `BusinessRuleException`) → trả đúng `StatusCode` + `ErrorCode` + `Message`.
  - `OperationCanceledException` (client hủy) → `499`, log `Information`.
  - Lỗi bất ngờ → `500`, log `LogError` đầy đủ stack trace trên server, trả `message` an toàn (chỉ kèm `errors.debug` ở `Development`, tuyệt đối ẩn ở `Production`).

### 5.4. Pagination, Filtering, Sorting, Searching
- Thứ tự chuẩn trong `CompanyService.GetAllAsync`:
  **Searching (`keyword`) → Filtering (`industry`, `minCapital`, `maxCapital`, `onlyActive`) → Đếm `TotalCount` → Sorting theo Whitelist + `ThenBy` tie-breaker → `Skip().Take()` (chặn trần `MaxPageSize = 100`) → Map `CompanySummaryResponse` → `PagedResult<T>`.**

### 5.5. OpenAPI 3.1, Swagger UI & API Versioning
- **XML Docs + Attributes:** `<GenerateDocumentationFile>true</GenerateDocumentationFile>`, `[Tags]`, `[Produces]`, `[Consumes]`, `[ProducesResponseType]` giúp Swagger UI (`/swagger`) hiển thị đủ mô tả tiếng Việt và schema của cả case thành công lẫn lỗi.
- **API Versioning (`Asp.Versioning`):**
  - `[ApiVersion("1.0")]` + `[Route("api/v{version:apiVersion}/companies")]`.
  - `ReportApiVersions = true` → tự trả header `api-supported-versions: 1.0`.
  - `MapOpenApi().WithDocumentPerVersion()` → tự sinh `/openapi/v1.json`, `/openapi/v2.json`... và nạp vào dropdown Swagger UI.
  - Chỉ tạo `v2` khi có **Breaking Change** (đổi tên/kiểu field, đổi cấu trúc response).

---

## Phần 6 — Bản đồ thư mục `Ioc.Api` (Đọc theo luồng 1 Request)

```text
Ioc.Api/
├── Program.cs                           # Khởi động, DI, JSON/ModelState, HTTP Pipeline
├── appsettings(.Development).json       # Cấu hình theo môi trường
├── Configuration/IocApiOptions.cs       # Options Pattern (IOptions<IocApiOptions>)
├── Extensions/
│   ├── ApiVersioningExtensions.cs       # Versioning + OpenAPI theo từng phiên bản
│   ├── OpenApiExtensions.cs             # MapOpenApi + Swagger UI (chỉ Development)
│   ├── MiddlewareExtensions.cs          # Thứ tự CorrelationId -> Logging -> ExceptionHandler
│   └── ServiceCollectionExtensions.cs   # Đăng ký Singleton Repository & Scoped Service
├── Middleware/
│   ├── CorrelationIdMiddleware.cs       # X-Correlation-Id & TraceIdentifier
│   ├── RequestLoggingMiddleware.cs      # X-Elapsed-Ms & Structured Log
│   └── GlobalExceptionHandler.cs        # IExceptionHandler bắt lỗi toàn cục
├── Exceptions/AppException.cs           # NotFound / Conflict / BusinessRule Exception
├── Common/
│   ├── ApiErrorCodes.cs                 # Hằng số mã lỗi UPPER_SNAKE_CASE
│   ├── ApiResponse.cs                   # Envelope { success, code, message, data, errors, traceId }
│   ├── ServiceResult.cs                 # Result Pattern giữa Service -> Controller
│   └── PagedResult.cs                   # Chuẩn phân trang Generic
├── Validation/NotInFutureDateAttribute.cs # Custom ValidationAttribute tái sử dụng
├── Contracts/Companies/*.cs             # Request & Response DTO + Data Annotations
├── Mappings/CompanyMappings.cs          # Ánh xạ tường minh Entity -> DTO
├── Models/CompanyEntity.cs              # Domain Entity nội bộ
├── Controllers/
│   ├── ApiControllerBase.cs             # Lớp nền (OkResponse, CreatedResponse, FromServiceResult)
│   ├── CompaniesController.cs           # Thin Controller /api/v{version}/companies
│   └── HealthController.cs              # /api/v{version}/health & test-error (Dev)
├── Services/
│   ├── ICompanyService.cs & CompanyService.cs
└── Repositories/
    ├── ICompanyRepository.cs & JsonCompanyRepository.cs
```

---

## Phần 7 — Top 12 lỗi kinh điển cần tránh (Đúc kết từ Buổi 01–20)

1. Dùng `double` cho tiền tệ thay vì `decimal`.
2. Dùng `DateTime.Now` (giờ local) để lưu DB thay vì `DateTime.UtcNow`.
3. Gọi `int.Parse(...)` hoặc `dict[key]` trực tiếp thay vì `TryParse` / `TryGetValue`.
4. Trả hoặc nhận trực tiếp Domain Entity ở Controller (gây lộ dữ liệu nội bộ & Over-Posting).
5. Quên tùy biến `InvalidModelStateResponseFactory` khiến format lỗi JSON bị lệch thành 2 chuẩn.
6. Đặt sai thứ tự Middleware (`RequestLogging` trước `CorrelationId` hoặc sau `UseExceptionHandler`).
7. Gắn response header sau `await next(context)` thay vì dùng `context.Response.OnStarting(...)`.
8. Tiêm `Scoped` service vào `Singleton` (Captive Dependency) hoặc dùng `static List` không khóa đa luồng trên Web API.
9. Không chặn trần `pageSize` hoặc cho `sortBy` nhận tên cột tự do không qua Whitelist.
10. Đếm `TotalCount` sau khi đã `.Take(pageSize)` hoặc quên `.ThenBy(...)` tie-breaker khi phân trang.
11. Lộ stack trace / chi tiết exception ra Production, hoặc bật `/swagger` công khai ở Production.
12. Dùng `.Result` / `.Wait()` trên `Task` hoặc viết `async void` làm nghẽn/crash server.

---

## Phần 8 — 10 câu hỏi tự kiểm tra nhanh trước khi sang Phase 03

Nếu bạn tự trả lời trôi chảy 8–10 câu dưới đây, bạn đã nắm vững 100% nền tảng để bước sang **Database, SQL & Entity Framework Core**:

1. Tại sao `CompanyEntity` có `InternalAuditNote` nhưng khi gọi `GET /api/v1/companies/{id}` lại không bị lộ ra JSON?
2. Tại sao `UpdateCompanyRequest` không chứa `TaxCode` và `EstablishedDate`?
3. Giải thích luồng chạy khi 1 request gửi `POST /api/v1/companies` với `charterCapital = 0` và `taxCode = "ABC"`: nó bị chặn ở bước nào, `CompanyService.CreateAsync` có chạy không?
4. Tại sao `CorrelationIdMiddleware` phải đứng **trước** `RequestLoggingMiddleware`, và `RequestLoggingMiddleware` phải đứng **trước** `UseExceptionHandler()`?
5. Trong `Ioc.Api`, tại sao `JsonCompanyRepository` đăng ký `Singleton` còn `CompanyService` đăng ký `Scoped`? Sang Phase 03 khi thay bằng EF Core `DbContext`, vòng đời của Repository sẽ đổi thành gì? *(Gợi ý: `Scoped`!)*
6. Tại sao trong `JsonCompanyRepository` phải dùng `SemaphoreSlim` và ghi qua file `.tmp`?
7. Sự khác nhau giữa `ServiceResult<T>` và `AppException` (`GlobalExceptionHandler`) là gì? Khi nào nên dùng cái nào?
8. Tại sao khi phân trang phải **Filter → Count → Sort → Skip/Take → Map** mà không được đảo thứ tự?
9. Khi nào giữ nguyên `/api/v1/...` và khi nào bắt buộc tạo `/api/v2/...`?
10. Tại sao `appsettings.Development.json` chỉ ghi 3 dòng trong mục `"IocApi"` nhưng `DefaultPageSize` vẫn đọc ra `10`?
