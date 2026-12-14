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
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 14 — Middleware và HTTP pipeline
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 15 — DI, Service layer, cấu hình ứng dụng
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 16 — Validation và Data Annotations
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 17 — Global exception handling, `ProblemDetails`
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 18 — Pagination, filtering, sorting, searching
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 19 — OpenAPI, Swagger và mô tả endpoint
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 20 — API versioning và quy ước thiết kế API
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 
