# Notes Phase 02: ASP.NET Core Web API & Thiết kế API (Tuần 3–4 | Buổi 11–20)

> Kế hoạch tương ứng: [Plan Phase 02](../plan/phase-02-aspnet-webapi.md)  
> Quay lại: [Mục lục Docs](../README.md)

---

## Buổi 11 — HTTP, REST, request/response, status code
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **Cấu trúc HTTP Request & Response:**
    - Request gồm: Request Line (`Method + Path + HTTP Version`), Headers (`Authorization`, `Content-Type`, `Accept`, `X-Correlation-Id`), và Body (chỉ dùng cho `POST`/`PUT`/`PATCH`, không dùng cho `GET`).
    - Response gồm: Status Line (`HTTP/1.1 201 Created`), Headers (`Content-Type`, `Location`, `Cache-Control`), và Body (JSON hoặc rỗng với `204 No Content`).
  - **RESTful Design Principles:**
    - Thiết kế xoay quanh **Resource** (danh từ số nhiều: `/api/v1/companies`), không dùng động từ (`/getCompanies`, `/createCompany`).
    - Phân biệt **Safe** (`GET` không làm thay đổi trạng thái server) và **Idempotent** (`GET`, `PUT`, `DELETE` gọi 1 lần hay N lần đều cho trạng thái đích giống nhau; `POST` thì không idempotent nên tạo trùng nếu retry không có idempotency key).
    - **Stateless:** Mỗi HTTP request phải tự mang đủ thông tin (token, query, body) để server xử lý độc lập, không lưu trạng thái phiên trên RAM server.
  - **Chuẩn hóa HTTP Status Code:**
    - `2xx`: `200 OK` (đọc/cập nhật có body), `201 Created` (tạo mới kèm header `Location`), `204 No Content` (xóa hoặc cập nhật không cần trả body).
    - `4xx`: `400 Bad Request` (sai validation/cú pháp), `401 Unauthorized` (chưa đăng nhập), `403 Forbidden` (không đủ quyền), `404 Not Found` (không thấy resource), `409 Conflict` (trùng mã số thuế / xung đột dữ liệu), `422 Unprocessable Entity` (vi phạm nghiệp vụ).
    - `5xx`: `500 Internal Server Error` (lỗi hệ thống, tuyệt đối không lộ stack trace ở production).
  - **Response Wrapper thống nhất `ApiResponse<T>`:** Mọi endpoint đều trả chung envelope `{ success, code, message, data, errors, traceId }` kết hợp đúng HTTP Status Code (`200`, `201`, `400`, `404`, `409`, `500`) — client vừa check nhanh `success`, rẽ nhánh logic theo `code`, hiển thị `message`, vừa tận dụng được HTTP status chuẩn.
- **So sánh với góc nhìn Mobile/Flutter client:**
  - Khi dùng `Dio` / `http` ở Flutter, cấu trúc `ApiResponse<T>` (`success`, `code`, `message`, `data`, `errors`) kết hợp đúng HTTP Status Code giúp parse bằng một generic class `ApiResponse<T>.fromJson(...)` duy nhất: kiểm tra `res.success`, rẽ nhánh hành vi theo `res.code` (VD: `TAX_CODE_ALREADY_EXISTS`), hiển thị ngay `res.message` (hoặc highlight field từ `res.errors`).
  - Định dạng `camelCase` JSON + ISO-8601 UTC (`DateTime.parse()` ở Dart) giúp model `freezed`/`json_serializable` ánh xạ thẳng không cần custom converter rườm rà.
- **Áp dụng vào IOC/ERP:**
  - Phác thảo bản hợp đồng API v1 đầy đủ tại [docs/api/v1-companies-contract.md](../api/v1-companies-contract.md) cho module `/api/v1/companies` dùng chuẩn `ApiResponse<T>` xuyên suốt (CRUD, tra cứu theo mã số thuế, tạm ngưng/kích hoạt, thống kê tổng quan, phân trang/lọc/sắp xếp).
  - Thống nhất quy tắc bảo vệ dữ liệu pháp lý: `taxCode` và `establishedDate` chỉ nhập khi `POST` tạo mới, không cho sửa qua `PUT`; `DELETE` trả `200 OK` kèm `ApiResponse` (`success: true`, `message`) thay vì `204` rỗng để client xử lý đồng nhất.
- **3 điều rút ra / Vấn đề còn vướng:**
  1. **Tránh anti-pattern trả `200 OK` cho mọi trường hợp kèm `{ "code": 404, "error": "..." }`:** Làm mất toàn bộ ý nghĩa của HTTP, gây khó cho reverse proxy, monitoring, caching và interceptor ở client.
  2. **Phân biệt rõ `401 Unauthorized` vs `403 Forbidden` và `400` vs `409`:** `401` là "chưa biết bạn là ai", `403` là "biết bạn là ai nhưng bạn không có quyền"; `400` là sai định dạng/validation đầu vào, `409` là xung đột trạng thái/dữ liệu đã tồn tại (VD: trùng `taxCode`).
  3. **Thiết kế API Contract trước khi viết Controller (Contract-first mindset):** Giúp Frontend/Flutter và Backend thống nhất schema request/response từ đầu, tránh việc trả nhầm trực tiếp domain entity ra ngoài.

## Buổi 12 — Tạo ASP.NET Core Web API, routing, controller
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **Cấu trúc project ASP.NET Core Web API (`Microsoft.NET.Sdk.Web`):**
    - `Program.cs` gồm 2 giai đoạn rõ ràng: đăng ký dịch vụ vào DI Container (`builder.Services.AddControllers()`, `AddOpenApi()`) và cấu hình HTTP Pipeline (`app.MapControllers()`, `app.Run()`).
    - `Properties/launchSettings.json` cấu hình URL/port (`http://localhost:5069`) và `ASPNETCORE_ENVIRONMENT=Development` khi chạy local.
    - Solution `.slnx` (`.NET 10`) gom cả `IocLearning` (Console Phase 01) và `Ioc.Api` (Web API Phase 02) để build chung mà không ảnh hưởng lẫn nhau (`DefaultItemExcludes` loại `Ioc.Api/**` khỏi Console csproj).
  - **Controller & Attribute Routing:**
    - Kế thừa `ControllerBase` (nhẹ hơn `Controller` vì không chứa View/Razor) và gắn `[ApiController]` để bật các hành vi chuẩn API (tự động model binding, trả `400` khi ModelState lỗi).
    - Định tuyến bằng `[Route("api/v1/companies")]` kết hợp `[HttpGet]`, `[HttpGet("{id:guid}")]`, `[HttpGet("by-tax-code/{taxCode}")]`, `[HttpPost]`, `[HttpDelete("{id:guid}")]`.
    - **Route Constraint (`:guid`):** giúp phân biệt đường dẫn rõ ràng và tự loại các `id` sai định dạng trước khi vào action.
  - **`ActionResult<T>` & `CreatedAtAction`:**
    - `ActionResult<ApiResponse<T>>` vừa định rõ kiểu dữ liệu trả về (hữu ích cho OpenAPI/Swagger), vừa cho phép trả các mã trạng thái khác nhau (`Ok`, `CreatedAtAction`, `BadRequest`, `StatusCode(404/409)`).
    - `CreatedAtAction(nameof(GetById), new { id = created.Id }, ...)` tự động sinh HTTP `201 Created` kèm header `Location`.
- **Áp dụng vào IOC/ERP:**
  - Tạo solution `IocLearning.slnx` và project `Ioc.Api` (.NET 10).
  - Dựng sẵn khung response thống nhất `ApiResponse<T>` (`success`, `code`, `message`, `data`, `errors`, `traceId`), `ApiErrorCodes`, và lớp nền `ApiControllerBase` tự gắn `HttpContext.TraceIdentifier`.
  - Xây dựng `HealthController` (`GET /api/v1/health`) và `CompaniesController` (`/api/v1/companies`) kèm file `Ioc.Api/Ioc.Api.http` và kiểm thử thực tế thành công các case `200`, `201` (có `Location`), `400`, `404`, `409`.
- **3 điều rút ra / Vấn đề còn vướng:**
  1. **Tạo `ApiControllerBase` ngay từ đầu giúp code Controller cực sạch:** Không phải lặp lại việc khởi tạo `ApiResponse<T>` và gắn `TraceId` ở từng action; sau này đổi format hay thêm metadata chỉ sửa một chỗ.
  2. **Đặt `DefaultItemExcludes` khi đặt project mới trong thư mục con của project cũ:** SDK-style `.csproj` tự động gom mọi file `**/*.cs` bên dưới thư mục chứa nó; nếu không exclude `Ioc.Api/**` trong `IocLearning.csproj` sẽ bị lỗi biên dịch trùng lặp.
  3. **Tránh nhầm `Controller` với `ControllerBase`:** Web API thuần JSON luôn kế thừa `ControllerBase` + `[ApiController]`, không kế thừa `Controller` (dành cho MVC có Razor View).

## Buổi 13 — DTO, JSON, model binding
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **Tại sao luôn tách Domain Entity khỏi DTO (Data Transfer Object)?**
    - **Bảo mật dữ liệu đầu ra:** Không làm lộ các trường nội bộ/nhạy cảm của Entity (ví dụ `InternalAuditNote`, `PasswordHash`) ra JSON response.
    - **Chống lỗ hổng Over-Posting (Mass Assignment):** `UpdateCompanyRequest` cố tình không chứa `TaxCode`, `EstablishedDate`, `IsActive`, nên client dù cố gửi thêm các trường này trong JSON cũng bị bỏ qua hoàn toàn.
    - **Tối ưu payload & tách coupling:** Danh sách dùng `CompanySummaryResponse` gọn nhẹ, chi tiết dùng `CompanyDetailResponse` đầy đủ; sau này đổi cấu trúc bảng DB (Phase 03) cũng không làm gãy API contract của Flutter/Web.
  - **Model Binding trong ASP.NET Core (4 nguồn chính):**
    - `[FromRoute]`: đọc tham số trên đường dẫn (`/companies/{id:guid}`, `/by-tax-code/{taxCode}`).
    - `[FromQuery]`: ánh xạ query string vào một object (`CompanyQueryRequest`: `?keyword=IOC&onlyActive=true&minCapital=...`).
    - `[FromBody]`: deserialize JSON body thành `CreateCompanyRequest` / `UpdateCompanyRequest` (mỗi action tối đa 1 `[FromBody]`).
    - `[FromHeader(Name = "X-Client-Platform")]`: đọc metadata từ HTTP request header.
  - **Cấu hình `System.Text.Json` & `InvalidModelStateResponseFactory`:**
    - `PropertyNamingPolicy = JsonNamingPolicy.CamelCase`, `PropertyNameCaseInsensitive = true`, `JsonStringEnumConverter` (serialize enum thành chữ thay vì số).
    - Tùy biến `ApiBehaviorOptions.InvalidModelStateResponseFactory` để ngay cả khi Model Binding thất bại (VD: gửi chuỗi cho trường `decimal` hoặc JSON sai cú pháp), ASP.NET Core vẫn trả về đúng format `ApiResponse<T>` (`success: false`, `code: "VALIDATION_ERROR"`, `message`, `errors`, `traceId`).
  - **Mapping tường minh (Extension Methods):** `entity.ToSummaryResponse()` / `entity.ToDetailResponse()` nhanh, dễ đọc, kiểm tra lỗi ngay lúc biên dịch (compile-time).
- **Áp dụng vào IOC/ERP:**
  - Tạo [CompanyEntity.cs](../../Ioc.Api/Models/CompanyEntity.cs) chứa trường nội bộ `InternalAuditNote` để chứng minh Response DTO không làm lộ dữ liệu nội bộ.
  - Tạo bộ DTO tại `Ioc.Api/Contracts/Companies/` (`CreateCompanyRequest`, `UpdateCompanyRequest`, `CompanyQueryRequest`, `CompanySummaryResponse`, `CompanyDetailResponse`, `CompanySummaryStatsResponse`) và [CompanyMappings.cs](../../Ioc.Api/Mappings/CompanyMappings.cs).
  - Bổ sung đầy đủ `PUT /api/v1/companies/{id}`, `POST /suspend`, `POST /activate`, `GET /summary` trong [CompaniesController.cs](../../Ioc.Api/Controllers/CompaniesController.cs) và cấu hình JSON/ModelState trong [Program.cs](../../Ioc.Api/Program.cs).
- **3 điều rút ra / Vấn đề còn vướng:**
  1. **Không bao giờ nhận hoặc trả trực tiếp Entity ở Controller:** Chỉ cần quên 1 trường nhạy cảm là lộ dữ liệu hoặc cho phép client tự sửa quyền/trạng thái (Over-Posting).
  2. **Nếu không tùy biến `InvalidModelStateResponseFactory`, format lỗi sẽ bị "2 chuẩn":** Lỗi do mình tự trả thì theo `ApiResponse<T>`, còn lỗi JSON sai kiểu do `[ApiController]` chặn trước lại trả `ProblemDetails` mặc định khiến Flutter client parse lỗi.
  3. **Gom Query Parameters vào class (`CompanyQueryRequest`) thay vì truyền 6–8 tham số rời vào action:** Code chữ ký method gọn hẳn, dễ mở rộng thêm `sortBy`, `page`, `pageSize` ở Buổi 18 mà không phá chữ ký controller.

## Buổi 14 — Middleware và HTTP pipeline
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **Mô hình "củ hành" (Onion / Russian Doll) của HTTP Pipeline:**
    - Mọi HTTP request đi qua lần lượt từng Middleware (`RequestDelegate next`): code **trước** `await next(context)` chạy ở chiều **request đi vào**, code **sau** `await next(context)` chạy ở chiều **response đi ra**.
    - **Thứ tự đăng ký trong `Program.cs` quyết định hành vi:** `CorrelationIdMiddleware` phải đặt **trước** `RequestLoggingMiddleware` thì log mới đọc được đúng `CorrelationId`.
  - **`HttpContext.Response.OnStarting(...)`:**
    - Không được sửa `Response.Headers` sau khi `await next(context)` đã bắt đầu ghi response body ra network (sẽ ném `InvalidOperationException: Headers are read-only`).
    - Dùng callback `context.Response.OnStarting(...)` để gắn `X-Correlation-Id` và `X-Elapsed-Ms` đúng thời điểm ngay trước khi response headers được flush.
  - **Structured Logging với `ILogger<T>`:**
    - Dùng message template có placeholder (`"[HTTP] {Method} {Path}{Query} -> {StatusCode} ({ElapsedMs:F2} ms) | CorrelationId: {CorrelationId}"`) thay vì string interpolation `$"..."` để sau này các hệ thống log (Seq, OpenTelemetry, ELK, Azure App Insights) có thể lọc/truy vấn theo từng trường.
    - Phân cấp log theo Status Code: `2xx/3xx` → `LogInformation`, `4xx` → `LogWarning`, `5xx` → `LogError`.
- **Áp dụng vào IOC/ERP:**
  - Tạo [CorrelationIdMiddleware.cs](../../Ioc.Api/Middleware/CorrelationIdMiddleware.cs): đọc hoặc tự sinh `X-Correlation-Id`, đồng bộ vào `HttpContext.TraceIdentifier` để `ApiResponse<T>.TraceId`, response header và console log dùng chung 1 mã duy nhất.
  - Tạo [RequestLoggingMiddleware.cs](../../Ioc.Api/Middleware/RequestLoggingMiddleware.cs): đo thời gian bằng `Stopwatch`, gắn `X-Elapsed-Ms` và log mọi HTTP call.
  - Tạo [MiddlewareExtensions.cs](../../Ioc.Api/Extensions/MiddlewareExtensions.cs) (`app.UseIocRequestPipeline()`) và gắn vào [Program.cs](../../Ioc.Api/Program.cs).
- **3 điều rút ra / Vấn đề còn vướng:**
  1. **Thứ tự Middleware cực kỳ quan trọng:** Đặt `RequestLoggingMiddleware` trước `CorrelationIdMiddleware` sẽ làm log không có mã `X-Correlation-Id` từ client gửi lên.
  2. **Luôn dùng `Response.OnStarting` khi thêm Response Header trong Middleware:** Gắn header sau `await next(context)` rất dễ gây crash khi response body đã được gửi đi trước đó.
  3. **Dùng Structured Logging (`{Method}`, `{StatusCode}`) thay vì `$"..."`:** Vừa tối ưu hiệu năng khi log level bị tắt, vừa chuẩn hóa dữ liệu log cho hệ thống giám sát production (IOC/ERP).

## Buổi 15 — DI, Service layer, cấu hình ứng dụng
- **Ngày học:** 14/12/2026
- **Kiến thức cốt lõi:**
  - **Kiến trúc phân lớp (Layered Architecture):**
    - **Controller (`CompaniesController`):** siêu mỏng (*Thin Controller*), chỉ nhận HTTP request, gọi `ICompanyService` kèm `CancellationToken`, rồi chuyển `ServiceResult<T>` thành `ApiResponse<T>`.
    - **Service (`ICompanyService` / `CompanyService`):** chứa toàn bộ quy tắc nghiệp vụ (lọc, thống kê, kiểm tra trùng `taxCode`, chuẩn hóa dữ liệu) và không phụ thuộc vào HTTP/Controller.
    - **Repository (`ICompanyRepository` / `JsonCompanyRepository`):** lo đọc/ghi dữ liệu bền vững xuống file JSON an toàn đa luồng bằng `SemaphoreSlim(1, 1)` và ghi nguyên tử (*atomic write* qua file `.tmp` + `File.Move`). Sang Phase 03 chỉ cần đổi cài đặt sang EF Core mà không phải sửa Service hay Controller.
  - **3 vòng đời Dependency Injection (DI Lifetimes) trong ASP.NET Core:**
    - **`Singleton`:** 1 instance duy nhất suốt đời ứng dụng → dùng cho `JsonCompanyRepository` (cần giữ `SemaphoreSlim` và cache đồng bộ giữa các request song song).
    - **`Scoped`:** 1 instance cho mỗi HTTP request → dùng cho `CompanyService` (và sau này là `DbContext` của EF Core).
    - **`Transient`:** tạo mới mỗi lần inject → dùng cho helper/validator nhẹ không có trạng thái.
  - **Cấu hình ứng dụng Strongly-Typed (`Options Pattern`):**
    - `appsettings.json` (mặc định) bị ghi đè tự động theo môi trường bởi `appsettings.Development.json` (VD: `Data/companies.dev.json`).
    - Ánh xạ section `"IocApi"` vào class `IocApiOptions` qua `services.Configure<IocApiOptions>(...)` rồi tiêm `IOptions<IocApiOptions>` thay vì đọc chuỗi rời rạc `Configuration["..."]`.
- **Áp dụng vào IOC/ERP:**
  - Tạo [IocApiOptions.cs](../../Ioc.Api/Configuration/IocApiOptions.cs), [ServiceResult.cs](../../Ioc.Api/Common/ServiceResult.cs), [ServiceCollectionExtensions.cs](../../Ioc.Api/Extensions/ServiceCollectionExtensions.cs).
  - Tạo [ICompanyRepository.cs](../../Ioc.Api/Repositories/ICompanyRepository.cs) & [JsonCompanyRepository.cs](../../Ioc.Api/Repositories/JsonCompanyRepository.cs), [ICompanyService.cs](../../Ioc.Api/Services/ICompanyService.cs) & [CompanyService.cs](../../Ioc.Api/Services/CompanyService.cs).
  - Làm mỏng [CompaniesController.cs](../../Ioc.Api/Controllers/CompaniesController.cs) (bỏ hoàn toàn `static List`) và cập nhật [HealthController.cs](../../Ioc.Api/Controllers/HealthController.cs) đọc cấu hình từ `IOptions<IocApiOptions>`.
- **3 điều rút ra / Vấn đề còn vướng:**
  1. **Tránh lỗi Captive Dependency:** Tuyệt đối **không** inject service `Scoped` vào trong một class `Singleton` (sẽ giữ object `Scoped` sống mãi hoặc ném lỗi lúc khởi động ở chế độ Development).
  2. **Web API chạy đa luồng (nhiều request song song):** Nếu dùng file JSON hoặc collection dùng chung ở `Singleton`, bắt buộc phải đồng bộ bằng `SemaphoreSlim` (hoặc `ConcurrentDictionary`), nếu không 2 request ghi file cùng lúc sẽ làm hỏng dữ liệu.
  3. **Tách `AddIocApplicationServices` ra file Extension riêng:** Giúp `Program.cs` gọn, đọc 1 lần thấy ngay toàn cảnh hệ thống thay vì phình to hàng trăm dòng khi thêm nhiều module ERP.

## Buổi 16 — Validation và Data Annotations
- **Ngày học:** 15/12/2026
- **Kiến thức cốt lõi:**
  - **2 tầng kiểm tra dữ liệu trong ASP.NET Core:**
    1. **Input Validation (trước khi vào Action):** kiểm tra định dạng, độ dài, miền giá trị bằng **Data Annotations** (`[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]`, `[Url]`), **Custom `ValidationAttribute`** (`[NotInFutureDate]`), và **`IValidatableObject`** (kiểm tra danh sách/liên trường). Nhờ `[ApiController]`, ASP.NET Core tự động chặn và trả `400 Bad Request` trước khi code trong Controller/Service kịp chạy.
    2. **Business Validation (trong tầng Service):** những quy tắc cần truy vấn kho dữ liệu/DB (VD: kiểm tra trùng `TaxCode` → `409 Conflict`).
  - **Tự viết `ValidationAttribute` vs `IValidatableObject`:**
    - `ValidationAttribute` ([NotInFutureDateAttribute.cs](../../Ioc.Api/Validation/NotInFutureDateAttribute.cs)): tái sử dụng ở nhiều DTO/property khác nhau (`EstablishedDate`, `JoinedDate`, `InvoiceDate`...).
    - `IValidatableObject.Validate(...)`: chỉ chạy **sau khi** các attribute trên property đã hợp lệ, phù hợp để kiểm tra quy tắc trên tập hợp (`Industries.Count <= 10`) hoặc so sánh giữa 2 trường với nhau (`StartDate <= EndDate`).
  - **Chuẩn hóa key lỗi `ModelState` sang `camelCase`:**
    - ASP.NET Core mặc định dùng tên property C# (`PascalCase`: `"CharterCapital"`), hoặc `"$.charterCapital"` nếu lỗi JSON parse. Dùng `NormalizeModelStateKey` trong `InvalidModelStateResponseFactory` ([Program.cs](../../Ioc.Api/Program.cs)) để mọi key lỗi luôn là `camelCase` khớp 100% với Flutter/Web form.
- **Áp dụng vào IOC/ERP:**
  - Tạo [NotInFutureDateAttribute.cs](../../Ioc.Api/Validation/NotInFutureDateAttribute.cs) kiểm tra ngày không nằm ở tương lai và từ năm 1900 trở đi.
  - Gắn đầy đủ Data Annotations + `IValidatableObject` lên [CreateCompanyRequest.cs](../../Ioc.Api/Contracts/Companies/CreateCompanyRequest.cs) (bao gồm Regex Mã số thuế VN `^\d{10}(-\d{3})?$`), [UpdateCompanyRequest.cs](../../Ioc.Api/Contracts/Companies/UpdateCompanyRequest.cs) và [CompanyQueryRequest.cs](../../Ioc.Api/Contracts/Companies/CompanyQueryRequest.cs).
  - Xóa toàn bộ đoạn `if` validate đầu vào thủ công trong [CompanyService.cs](../../Ioc.Api/Services/CompanyService.cs).
- **3 điều rút ra / Vấn đề còn vướng:**
  1. **Không bao giờ tin validation ở Flutter/Web client:** Client chỉ validate để UX mượt; Backend **bắt buộc** validate lại ở server vì bất kỳ ai cũng có thể gọi thẳng API bằng Postman/curl.
  2. **`[Range]` với `decimal` phải dùng overload `typeof(decimal)`:** `[Range(typeof(decimal), "1", "1000000000000000")]` thay vì `[Range(1, ...)]` (dùng `double`, dễ mất chính xác với tiền tệ lớn).
  3. **Lưu ý thứ tự chạy của `IValidatableObject`:** ASP.NET Core chỉ gọi `Validate(...)` khi các attribute cơ bản (`[Required]`, `[Range]`, `[RegularExpression]`...) đã pass hết — tránh việc báo lỗi chồng chéo khi dữ liệu cơ bản còn thiếu.

## Buổi 17 — Global exception handling, `ProblemDetails`
- **Ngày học:** 15/12/2026
- **Kiến thức cốt lõi:**
  - **Cơ chế `IExceptionHandler` (.NET 8–10):**
    - Thay vì đặt `try/catch` rải rác khắp Controller hay viết middleware thủ công kiểu cũ, ta triển khai `IExceptionHandler` (`TryHandleAsync`) và đăng ký bằng `builder.Services.AddExceptionHandler<GlobalExceptionHandler>()` + `AddProblemDetails()` + `app.UseExceptionHandler()`.
    - Trả `true` từ `TryHandleAsync` báo cho pipeline biết exception đã được xử lý xong; có thể đăng ký nhiều `IExceptionHandler` nối tiếp nhau theo chuỗi nếu cần.
  - **Thứ tự Middleware sống còn khi có `UseExceptionHandler()`:**
    - `CorrelationIdMiddleware` → `RequestLoggingMiddleware` → `UseExceptionHandler()` → `MapControllers()`.
    - Đặt `CorrelationIdMiddleware` ngoài cùng để ngay cả lỗi `500` vẫn có đúng `TraceId`; đặt `RequestLoggingMiddleware` trước `UseExceptionHandler()` để log ghi nhận chính xác status `500`/`422`/`404` sau khi handler xử lý xong.
  - **Phân loại Exception & Bảo mật thông tin lỗi:**
    - `AppException` (`NotFoundException` `404`, `ConflictException` `409`, `BusinessRuleException` `422`): lỗi có chủ đích, log `Warning`, trả đúng `StatusCode` + `ErrorCode` + `Message`.
    - `OperationCanceledException` (khi `RequestAborted` bị kích hoạt): client tự ngắt kết nối → trả `499`, log `Information` (tránh làm ồn hệ thống cảnh báo `500`).
    - Lỗi không lường trước (`Exception` khác): log `LogError` đầy đủ stack trace trên server, trả `500` với thông điệp an toàn (`INTERNAL_SERVER_ERROR`) — tuyệt đối **không** lộ stack trace ở Production (chỉ kèm `errors.debug` khi `environment.IsDevelopment()`).
  - **`ProblemDetails` (RFC 9457) vs `ApiResponse<T>`:**
    - ASP.NET Core có sẵn `AddProblemDetails()` cho chuẩn RFC 9457; trong dự án này ta bật `AddProblemDetails()` làm hạ tầng cho `UseExceptionHandler()`, đồng thời ánh xạ output về đúng `ApiResponse<object>` (`success`, `code`, `message`, `data`, `errors`, `traceId`) để Flutter client chỉ phải parse 1 cấu trúc duy nhất.
- **Áp dụng vào IOC/ERP:**
  - Tạo [AppException.cs](../../Ioc.Api/Exceptions/AppException.cs) (`NotFoundException`, `ConflictException`, `BusinessRuleException`).
  - Tạo [GlobalExceptionHandler.cs](../../Ioc.Api/Middleware/GlobalExceptionHandler.cs) và gắn vào [Program.cs](../../Ioc.Api/Program.cs) + [MiddlewareExtensions.cs](../../Ioc.Api/Extensions/MiddlewareExtensions.cs).
  - Thêm endpoint test lỗi chỉ chạy ở `Development`: `GET /api/v1/health/test-error?type=unhandled|notfound|conflict|business` trong [HealthController.cs](../../Ioc.Api/Controllers/HealthController.cs).
- **3 điều rút ra / Vấn đề còn vướng:**
  1. **Quên `builder.Services.AddProblemDetails()` khi gọi `app.UseExceptionHandler()` không tham số sẽ báo lỗi lúc khởi động:** ASP.NET Core yêu cầu có `IProblemDetailsService` hoặc đường dẫn fallback để kích hoạt `UseExceptionHandler()`.
  2. **Không trả stack trace / thông báo SQL ra Production:** Kẻ tấn công có thể dựa vào thông báo lỗi chi tiết để dò tên bảng, phiên bản DB, cấu trúc thư mục server; chỉ log chi tiết ra server log kèm `TraceId`.
  3. **Khi nào dùng `ServiceResult<T>` vs ném `AppException`:** Các luồng nghiệp vụ phổ biến dự đoán được (tìm không thấy, trùng MST) dùng `ServiceResult<T>` rõ ràng và nhanh; các lỗi bất thường/vi phạm sâu trong domain hoặc lỗi hệ thống để `GlobalExceptionHandler` lo.

## Buổi 18 — Pagination, filtering, sorting, searching
- **Ngày học:** 15/12/2026
- **Kiến thức cốt lõi:**
  - **Thứ tự xử lý chuẩn cho API danh sách (rất quan trọng cả khi chuyển sang SQL/EF Core ở Phase 03):**
    1. **Searching & Filtering** (lọc trước để giảm tập dữ liệu).
    2. **Đếm `TotalCount`** trên tập **đã lọc** (không phải đếm trên toàn bộ bảng hay đếm sau khi cắt trang!).
    3. **Sorting** theo **Whitelist an toàn** (`AllowedSortFields`: `name`, `charterCapital`, `establishedDate`, `createdAtUtc`, `employeeCount` + `ThenBy` làm tie-breaker để thứ tự trang không bị nhảy lung tung khi 2 bản ghi trùng giá trị sort).
    4. **Pagination:** `Skip((page - 1) * pageSize).Take(pageSize)` với chặn trần `MaxPageSize` (100) từ `IOptions<IocApiOptions>`.
    5. **Mapping sang `CompanySummaryResponse`** chỉ cho các bản ghi của trang hiện tại (tối ưu bộ nhớ/CPU).
  - **`PagedResult<T>` Generic:**
    - Đóng gói `Items`, `Page`, `PageSize`, `TotalCount` cùng 3 property tính sẵn `TotalPages`, `HasPreviousPage`, `HasNextPage` — giúp Flutter `ListView` / Infinite Scroll quyết định ngay có load trang tiếp theo hay không.
  - **An toàn Query Parameters:**
    - Chặn `pageSize > 100` (tránh tấn công DoS đòi tải 1 triệu dòng 1 lần).
    - Chặn `sortBy` nằm ngoài whitelist (tránh lỗi runtime hoặc SQL/Dynamic-LINQ injection).
    - Kiểm tra liên trường `minCapital <= maxCapital` trong `IValidatableObject`.
- **Áp dụng vào IOC/ERP:**
  - Tạo [PagedResult.cs](../../Ioc.Api/Common/PagedResult.cs).
  - Nâng cấp [CompanyQueryRequest.cs](../../Ioc.Api/Contracts/Companies/CompanyQueryRequest.cs) đủ 4 nhóm Searching, Filtering, Sorting (whitelist), Pagination.
  - Nâng cấp [CompanyService.cs](../../Ioc.Api/Services/CompanyService.cs) & [CompaniesController.cs](../../Ioc.Api/Controllers/CompaniesController.cs) trả về `ApiResponse<PagedResult<CompanySummaryResponse>>` đúng hợp đồng v1.
  - Mở rộng dữ liệu mẫu trong [JsonCompanyRepository.cs](../../Ioc.Api/Repositories/JsonCompanyRepository.cs) lên 5 doanh nghiệp để kiểm thử phân trang thực tế.
- **3 điều rút ra / Vấn đề còn vướng:**
  1. **Luôn chặn trần `pageSize` trên server (`Math.Clamp` + `[Range(1, 100)]`):** Không bao giờ tin client; chỉ 1 request `?pageSize=1000000` không kiểm soát có thể làm tràn RAM server.
  2. **Luôn có `ThenBy` phụ khi sort theo trường có thể trùng giá trị (VD: `charterCapital`, `establishedDate`):** Nếu không có tie-breaker ổn định, cùng 1 bản ghi có thể xuất hiện ở cả trang 1 lẫn trang 2 (hoặc bị mất) khi phân trang.
  3. **Bắt buộc lọc `SortBy` bằng Whitelist thay vì nhận tên cột tự do:** Khi sang EF Core / SQL ở Phase 03, quy tắc whitelist này giúp ánh xạ sang `Expression` an toàn 100%, không bao giờ dính lỗi bảo mật.

## Buổi 19 — OpenAPI, Swagger và mô tả endpoint
- **Ngày học:** 15/12/2026
- **Kiến thức cốt lõi:**
  - **Phân biệt OpenAPI vs Swagger UI (chuẩn mới .NET 9–10):**
    - **OpenAPI** là đặc tả chuẩn (JSON/YAML, hiện tại là `OpenAPI 3.1.1`) mô tả toàn bộ endpoint, tham số, request/response schema — được sinh tích hợp sẵn bởi gói chính chủ `Microsoft.AspNetCore.OpenApi` tại `/openapi/v1.json`.
    - **Swagger UI** (`Swashbuckle.AspNetCore.SwaggerUI`) là giao diện web đọc file `/openapi/v1.json` để hiển thị trực quan và cho phép bấm **Try it out** ngay trên trình duyệt tại `/swagger`.
  - **XML Documentation Comments tự động vào OpenAPI:**
    - Bật `<GenerateDocumentationFile>true</GenerateDocumentationFile>` (kèm `<NoWarn>$(NoWarn);1591</NoWarn>`) trong `Ioc.Api.csproj` → .NET 10 tự động đọc toàn bộ `/// <summary>` và `/// <remarks>` trên Controller/DTO đưa thẳng vào `/openapi/v1.json` và Swagger UI mà không cần cấu hình rườm rà.
  - **Mô tả rõ hợp đồng từng Endpoint bằng Attributes:**
    - `[Tags("Companies")]`: nhóm endpoint trên Swagger UI.
    - `[Produces("application/json")]` & `[Consumes("application/json")]`: khai báo rõ MIME type.
    - `[ProducesResponseType(typeof(ApiResponse<...>), StatusCodes.Status200OK)]` (`201`, `400`, `404`, `409`...): giúp Swagger UI hiển thị đầy đủ schema của **cả case thành công lẫn case lỗi**, đồng thời công cụ sinh client SDK (VD: OpenAPI Generator cho Flutter/Dart) sinh code chính xác.
  - **Bảo mật tài liệu API:** Chỉ bật `MapOpenApi()` và `UseSwaggerUI()` khi `app.Environment.IsDevelopment()` (tránh lộ toàn bộ danh sách API nội bộ ra Internet ở Production).
- **Áp dụng vào IOC/ERP:**
  - Cài `Swashbuckle.AspNetCore.SwaggerUI` và bật XML docs trong [Ioc.Api.csproj](../../Ioc.Api/Ioc.Api.csproj).
  - Tạo [OpenApiExtensions.cs](../../Ioc.Api/Extensions/OpenApiExtensions.cs) dùng `AddDocumentTransformer` tùy biến `OpenApiInfo` (`IOC/ERP Backend API v1`) và `UseSwaggerUI` trỏ về `/openapi/v1.json`.
  - Bổ sung đầy đủ `<summary>`, `<remarks>`, `[Tags]`, `[Consumes]`, `[ProducesResponseType]` trên [CompaniesController.cs](../../Ioc.Api/Controllers/CompaniesController.cs), [HealthController.cs](../../Ioc.Api/Controllers/HealthController.cs) và [ApiControllerBase.cs](../../Ioc.Api/Controllers/ApiControllerBase.cs).
- **3 điều rút ra / Vấn đề còn vướng:**
  1. **Trên .NET 9–10 không cần cài cả bộ `Swashbuckle.AspNetCore` nặng nề:** Dùng `Microsoft.AspNetCore.OpenApi` chính chủ sinh JSON + chỉ cài thêm `Swashbuckle.AspNetCore.SwaggerUI` (hoặc Scalar) cho giao diện là gọn và chuẩn nhất.
  2. **Thiếu `[ProducesResponseType]` cho lỗi (`400`, `404`, `409`) khiến Swagger chỉ hiện mỗi `200`:** Frontend/Flutter dev nhìn Swagger sẽ không biết endpoint có thể trả những mã lỗi nào.
  3. **Bật `DisplayRequestDuration()` trên Swagger UI:** Hiện ngay thời gian phản hồi (ms) cho mỗi lần bấm *Try it out*, rất tiện kiểm tra hiệu năng song song với `X-Elapsed-Ms`.

## Buổi 20 — API versioning và quy ước thiết kế API
- **Ngày học:** 15/12/2026
- **Kiến thức cốt lõi:**
  - **Chiến lược API Versioning thực chiến:**
    - **URL Segment (`/api/v1/...`, `/api/v2/...`):** rõ ràng, dễ cache, dễ test trên trình duyệt/Postman/Swagger và chuẩn phổ biến nhất cho REST API kết nối Mobile/Flutter.
    - Hai kiểu khác ít dùng hơn cho REST công khai: Query String (`?api-version=1.0`) và Header (`X-Api-Version: 1.0`).
  - **Thư viện chính chủ `Asp.Versioning` (.NET 10):**
    - `Asp.Versioning.Mvc` + `Asp.Versioning.Mvc.ApiExplorer` + `Asp.Versioning.OpenApi`:
      - `[ApiVersion("1.0")]` và `[Route("api/v{version:apiVersion}/companies")]` thay cho việc hard-code `"v1"` trong từng route.
      - `ReportApiVersions = true`: tự động trả header `api-supported-versions: 1.0` (và `api-deprecated-versions` khi đánh dấu `[ApiVersion("1.0", Deprecated = true)]`).
      - `GroupNameFormat = "'v'VVV"` + `SubstituteApiVersionInUrl = true` + `app.MapOpenApi().WithDocumentPerVersion()`: tự động sinh tài liệu `/openapi/v1.json`, `/openapi/v2.json`... và hiển thị dropdown chọn phiên bản ngay trên Swagger UI (`/swagger`).
  - **Quy ước thiết kế API nhất quán (tổng kết Phase 02):**
    - URL: danh từ số nhiều, chữ thường, phân tách bằng `-` (`/api/v1/companies`, `/by-tax-code/{taxCode}`).
    - Payload: luôn dùng Request/Response DTO, không trả trực tiếp Entity.
    - Response: bọc thống nhất `ApiResponse<T>` (`success`, `code`, `message`, `data`, `errors`, `traceId`) kèm HTTP Status Code chuẩn (`200`, `201`, `400`, `404`, `409`, `422`, `500`).
    - Danh sách: luôn có phân trang `PagedResult<T>`, lọc, tìm kiếm, sắp xếp theo whitelist và chặn trần `pageSize`.
    - Vận hành: `X-Correlation-Id`, `X-Elapsed-Ms`, structured logging, `GlobalExceptionHandler` ẩn stack trace ở Production.
- **Áp dụng vào IOC/ERP:**
  - Tạo [ApiVersioningExtensions.cs](../../Ioc.Api/Extensions/ApiVersioningExtensions.cs) tích hợp `AddApiVersioning().AddMvc().AddApiExplorer().AddOpenApi()`.
  - Nâng cấp [OpenApiExtensions.cs](../../Ioc.Api/Extensions/OpenApiExtensions.cs) dùng `MapOpenApi().WithDocumentPerVersion()` và tự động duyệt `app.DescribeApiVersions()` để nạp mọi phiên bản vào Swagger UI.
  - Gắn `[ApiVersion("1.0")]` và `[Route("api/v{version:apiVersion}/...")]` lên [CompaniesController.cs](../../Ioc.Api/Controllers/CompaniesController.cs) và [HealthController.cs](../../Ioc.Api/Controllers/HealthController.cs).
- **3 điều rút ra / Vấn đề còn vướng:**
  1. **Chỉ tạo `v2` khi có Breaking Change (đổi tên/kiểu field, đổi cấu trúc response, bỏ field bắt buộc):** Thêm field mới optional thì giữ nguyên `v1` để tránh nhân đôi code bảo trì không cần thiết.
  2. **Kết hợp `Asp.Versioning.OpenApi` với `MapOpenApi().WithDocumentPerVersion()` trên .NET 10:** Loại bỏ hoàn toàn cảnh báo `AV0029`/`AV0030` và đảm bảo khi thêm `v2` trong tương lai, Swagger UI tự động có thêm mục chọn `IOC/ERP API V2` mà không cần sửa `Program.cs`.
  3. **Khi `ReportApiVersions = true`, client/monitoring nhìn ngay response header `api-supported-versions` và `api-deprecated-versions`:** Giúp đội Mobile/Flutter chủ động lên kế hoạch nâng cấp app trước khi tắt phiên bản API cũ.
