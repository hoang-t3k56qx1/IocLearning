# Plan Phase 02: ASP.NET Core Web API & Thiết kế API (Tuần 3–4 | Buổi 11–20)

> Ghi chú học tập tương ứng: [Notes Phase 02](../notes/phase-02-aspnet-webapi.md)  
> Quay lại: [Mục lục Docs](../README.md)

## Mục tiêu & Mốc nghiệm thu (Cuối tuần 4)

- Xây dựng được Web API CRUD hoàn chỉnh với phân lớp rõ ràng (Controller → Service).
- Áp dụng DTO, Validation, Global Exception Handling (`ProblemDetails`).
- Hỗ trợ Pagination, Filtering, Sorting, Searching, API Versioning và tài liệu Swagger/OpenAPI.

---

## Tuần 3 — ASP.NET Core Web API

| Buổi | Nội dung | Sản phẩm đầu ra | Trạng thái |
| :---: | :--- | :--- | :---: |
| 11 | HTTP, REST, request/response, status code | Phác thảo hợp đồng API ([v1-companies-contract.md](../api/v1-companies-contract.md)) | `[x]` |
| 12 | Tạo ASP.NET Core Web API, routing, controller | API đầu tiên (`Ioc.Api` + `CompaniesController` + `ApiResponse<T>`) | `[x]` |
| 13 | DTO, JSON, model binding | API nhận và trả DTO (`Contracts/Companies/`, `CompanyMappings`, JSON & ModelState) | `[x]` |
| 14 | Middleware và HTTP pipeline | Middleware xử lý request (`CorrelationIdMiddleware`, `RequestLoggingMiddleware`) | `[x]` |
| 15 | DI, Service layer, cấu hình ứng dụng | API `Company` có phân lớp (Controller → `CompanyService` → `JsonCompanyRepository` + `IOptions<IocApiOptions>`) | `[x]` |

---

## Tuần 4 — Thiết kế API tốt

| Buổi | Nội dung | Sản phẩm đầu ra | Trạng thái |
| :---: | :--- | :--- | :---: |
| 16 | Validation và Data Annotations | Kiểm tra dữ liệu đầu vào (`Data Annotations`, `[NotInFutureDate]`, `IValidatableObject`, `camelCase` errors) | `[x]` |
| 17 | Global exception handling, `ProblemDetails` | Chuẩn lỗi API thống nhất (`GlobalExceptionHandler : IExceptionHandler`, `AppException`) | `[x]` |
| 18 | Pagination, filtering, sorting, searching | API danh sách có phân trang (`PagedResult<T>`, whitelist sorting, `MaxPageSize` guard) | `[x]` |
| 19 | OpenAPI, Swagger và mô tả endpoint | Tài liệu API có thể kiểm thử (`/openapi/v1.json`, `/swagger`, XML docs, `[ProducesResponseType]`) | `[x]` |
| 20 | API versioning và quy ước thiết kế API | Bộ API `v1` nhất quán (`/api/v{version:apiVersion}/...`, `Asp.Versioning`, versioned OpenAPI) | `[x]` |

---

## Nguyên tắc IOC/ERP áp dụng ở Phase 02

- Không trả trực tiếp entity ra API; luôn dùng Request/Response DTO.
- Kiểm tra dữ liệu đầu vào ở server, không tin dữ liệu từ client.
- Chuẩn hóa HTTP status code và định dạng lỗi (`ProblemDetails`).

## Checklist hoàn thành Phase 02

- [x] Hoàn thành đủ 10 buổi và kiểm thử tất cả endpoint qua Swagger / Postman / Bruno.
- [x] Bộ API `/api/v1/companies` có đầy đủ CRUD, validation, phân trang/lọc và chuẩn lỗi thống nhất.
- [x] Đã review code cuối tuần 4 và cập nhật [Notes Phase 02](../notes/phase-02-aspnet-webapi.md).
