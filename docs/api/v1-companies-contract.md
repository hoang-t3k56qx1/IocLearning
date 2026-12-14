# Hợp đồng API v1 — Module Quản lý Doanh nghiệp (IOC/ERP)

> Tài liệu sản phẩm đầu ra của **Buổi 11 (Phase 02)** — làm chuẩn thiết kế cho toàn bộ các buổi 12–20 khi xây dựng `Ioc.Api`.

---

## 1. Quy ước chung (REST & HTTP)

- **Base URL (local dev):** `https://localhost:7001/api/v1` (hoặc `http://localhost:5001/api/v1`)
- **Định dạng dữ liệu:** JSON (`Content-Type: application/json; charset=utf-8`), quy ước đặt tên trường **`camelCase`** (chuẩn mặc định của `System.Text.Json` trong ASP.NET Core và khớp với `json_serializable` / `freezed` ở Flutter).
- **Quy ước URI:**
  - Dùng danh từ số nhiều, chữ thường, phân tách bằng dấu gạch ngang (`kebab-case`): `/api/v1/companies`, `/api/v1/companies/{id}/employees`.
  - **Không** đặt động từ trong URI (tránh `/getCompanies`, `/createCompany`, `/deleteCompany`); dùng HTTP Method để diễn đạt hành động.
  - Ngoại lệ hợp lệ (RPC-style sub-resource cho chuyển trạng thái nghiệp vụ rõ ràng): `POST /api/v1/companies/{id}/suspend`, `POST /api/v1/companies/{id}/activate`.
- **Thời gian & Tiền tệ:**
  - Thời điểm (`DateTime`): ISO-8601 UTC (`2026-12-14T09:30:00Z`).
  - Ngày (`DateOnly`): `YYYY-MM-DD` (`2018-05-10`).
  - Tiền tệ (`decimal`): số nguyên/thập phân chính xác theo VND (không dùng `float`/`double`).
- **Quy tắc DTO:** Không bao giờ trả trực tiếp domain entity (`Company`, `Employee`) ra JSON response. Mọi endpoint đều dùng **Request DTO** và **Response DTO** riêng biệt.

---

## 2. Bảng ánh xạ HTTP Method & Status Code

| HTTP Method | Mục đích | Safe? | Idempotent? | Status Code thành công |
| :--- | :--- | :---: | :---: | :--- |
| `GET` | Lấy danh sách hoặc chi tiết tài nguyên | Có | Có | `200 OK` |
| `POST` | Tạo mới tài nguyên hoặc kích hoạt hành động | Không | Không | `201 Created` (kèm header `Location`) hoặc `200 OK` / `202 Accepted` |
| `PUT` | Cập nhật toàn bộ tài nguyên | Không | Có | `200 OK` hoặc `204 No Content` |
| `PATCH` | Cập nhật một phần tài nguyên (VD: đổi vốn điều lệ, trạng thái) | Không | Tùy thiết kế | `200 OK` hoặc `204 No Content` |
| `DELETE` | Xóa (hoặc soft-delete) tài nguyên | Không | Có | `200 OK` (trả `ApiResponse` có `success: true`, `message`) |

### Bảng mã lỗi HTTP chuẩn hóa

| Status Code | Ý nghĩa | Khi nào trả về trong IOC/ERP |
| :--- | :--- | :--- |
| `400 Bad Request` | Dữ liệu đầu vào sai cú pháp hoặc vi phạm validation | Thiếu `name`, `charterCapital <= 0`, `pageSize > 100`, JSON sai định dạng |
| `401 Unauthorized` | Chưa xác thực *(Phase 04)* | Thiếu hoặc hết hạn JWT access token |
| `403 Forbidden` | Đã xác thực nhưng không đủ quyền *(Phase 04)* | User thường gọi API xóa doanh nghiệp chỉ dành cho Admin |
| `404 Not Found` | Không tìm thấy tài nguyên | `id` hoặc `taxCode` không tồn tại |
| `409 Conflict` | Xung đột trạng thái / dữ liệu duy nhất | Trùng mã số thuế (`taxCode`) khi tạo mới doanh nghiệp |
| `422 Unprocessable Entity` | Cú pháp đúng nhưng vi phạm quy tắc nghiệp vụ | Thêm nhân viên vào doanh nghiệp đang tạm ngưng (`isActive = false`) |
| `500 Internal Server Error` | Lỗi hệ thống không mong muốn | Lỗi I/O, lỗi DB chưa được xử lý (không lộ stack trace ra production) |

---

## 3. Chuẩn cấu trúc Response thống nhất (`ApiResponse<T>`)

Mọi response từ API (cả thành công lẫn thất bại) đều bọc trong một cấu trúc thống nhất `ApiResponse<T>` kết hợp với **HTTP Status Code chuẩn REST**:

- `success` (`bool`): biến kiểm tra nhanh request thành công (`true`) hay thất bại (`false`).
- `code` (`string`): mã kết quả/mã lỗi cố định dạng `UPPER_SNAKE_CASE` để client xử lý logic chính xác (không cần so sánh chuỗi `message`).
- `message` (`string`): thông điệp rõ ràng cho client/UI (khi lỗi, client hiển thị hoặc xử lý theo `message`).
- `data` (`T?`): dữ liệu trả về khi thành công (`null` khi lỗi hoặc không có payload).
- `errors` (`Record<string, string[]>?`): danh sách lỗi chi tiết theo từng field (chỉ xuất hiện khi lỗi validation `400`).
- `traceId` (`string?`): mã truy vết request để đối chiếu log server.

### 3.1. Response thành công (`200 OK` / `201 Created`)

```json
{
  "success": true,
  "code": "SUCCESS",
  "message": "Lấy thông tin doanh nghiệp thành công.",
  "data": { ... },
  "errors": null,
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-00"
}
```

### 3.2. Response lỗi nghiệp vụ / hệ thống (`404`, `409`, `422`, `500`)

```json
{
  "success": false,
  "code": "TAX_CODE_ALREADY_EXISTS",
  "message": "Doanh nghiệp với mã số thuế '0101234567' đã tồn tại trong hệ thống.",
  "data": null,
  "errors": null,
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-00"
}
```

### 3.3. Response lỗi Validation (`400 Bad Request`)

> `message` tự động lấy **câu lỗi đầu tiên** để client hiển thị ngay (Toast/Dialog) mà không cần đọc `errors`; đồng thời vẫn kèm `errors` theo từng field để form highlight chính xác ô nhập liệu bị sai.

```json
{
  "success": false,
  "code": "VALIDATION_ERROR",
  "message": "Tên doanh nghiệp không được để trống.",
  "data": null,
  "errors": {
    "name": ["Tên doanh nghiệp không được để trống."],
    "charterCapital": ["Vốn điều lệ phải lớn hơn 0."]
  },
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-00"
}
```

### 3.4. Bảng quy ước mã `code` chuẩn

| `code` | HTTP Status | Ý nghĩa |
| :--- | :---: | :--- |
| `SUCCESS` | `200` / `201` | Xử lý thành công |
| `VALIDATION_ERROR` | `400` | Dữ liệu đầu vào không hợp lệ |
| `BAD_REQUEST` | `400` | Request sai cú pháp / JSON lỗi |
| `UNAUTHORIZED` | `401` | Chưa xác thực hoặc token hết hạn *(Phase 04)* |
| `FORBIDDEN` | `403` | Không đủ quyền truy cập *(Phase 04)* |
| `COMPANY_NOT_FOUND` | `404` | Không tìm thấy doanh nghiệp |
| `TAX_CODE_ALREADY_EXISTS` | `409` | Mã số thuế đã tồn tại |
| `COMPANY_INACTIVE` | `422` | Doanh nghiệp đang tạm ngưng, không thể thao tác |
| `INTERNAL_SERVER_ERROR` | `500` | Lỗi hệ thống không mong muốn |

> **Ghi chú kiến trúc:** Trong Phase 02 (Buổi 17), chúng ta vẫn học cơ chế Global Exception Handling (`IExceptionHandler`) và `ProblemDetails` của ASP.NET Core, đồng thời ánh xạ toàn bộ exception/validation error về đúng format `ApiResponse<T>` có `success: false` và `message` nhất quán.

---

## 4. Danh sách Endpoint `/api/v1/companies`

| Method | Endpoint | Mô tả | Status Codes |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/companies` | Danh sách doanh nghiệp (phân trang, lọc, tìm kiếm, sắp xếp) | `200`, `400` |
| `GET` | `/api/v1/companies/{id:guid}` | Xem chi tiết một doanh nghiệp theo `Id` | `200`, `404` |
| `GET` | `/api/v1/companies/by-tax-code/{taxCode}` | Tra cứu nhanh doanh nghiệp theo Mã số thuế | `200`, `404` |
| `POST` | `/api/v1/companies` | Tạo mới doanh nghiệp | `201`, `400`, `409` |
| `PUT` | `/api/v1/companies/{id:guid}` | Cập nhật thông tin doanh nghiệp | `200`, `400`, `404` |
| `DELETE` | `/api/v1/companies/{id:guid}` | Xóa doanh nghiệp khỏi hệ thống | `200`, `404` |
| `POST` | `/api/v1/companies/{id:guid}/suspend` | Tạm ngưng hoạt động doanh nghiệp | `200`, `404` |
| `POST` | `/api/v1/companies/{id:guid}/activate` | Kích hoạt lại doanh nghiệp | `200`, `404` |
| `GET` | `/api/v1/companies/summary` | Thống kê tổng quan (số DN hoạt động, tổng nhân sự, tổng vốn) | `200` |

---

## 5. Chi tiết Request / Response DTO

### 5.1. `GET /api/v1/companies`

**Query Parameters:**
- `keyword` (`string?`): tìm theo tên hoặc mã số thuế.
- `industry` (`string?`): lọc theo ngành nghề (không phân biệt hoa thường).
- `minCapital` (`decimal?`): vốn điều lệ tối thiểu.
- `onlyActive` (`bool`, mặc định `false`): chỉ lấy doanh nghiệp đang hoạt động.
- `sortBy` (`string?`, mặc định `name`): `name` | `charterCapital` | `establishedDate` | `createdAtUtc`.
- `sortDir` (`string?`, mặc định `asc`): `asc` | `desc`.
- `page` (`int`, mặc định `1`, tối thiểu `1`).
- `pageSize` (`int`, mặc định `10`, trong khoảng `1..100`).

**Response `200 OK` (`ApiResponse<PagedResult<CompanySummaryResponse>>`):**

```json
{
  "success": true,
  "code": "SUCCESS",
  "message": "Lấy danh sách doanh nghiệp thành công.",
  "data": {
    "items": [
      {
        "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "name": "Công ty TNHH Công nghệ Việt",
        "taxCode": "0101234567",
        "address": "Quận 1, TP. Hồ Chí Minh",
        "charterCapital": 15000000000,
        "establishedDate": "2018-05-10",
        "isActive": true,
        "industries": ["CNTT", "Phần mềm"],
        "employeeCount": 42
      }
    ],
    "page": 1,
    "pageSize": 10,
    "totalCount": 1,
    "totalPages": 1,
    "hasPreviousPage": false,
    "hasNextPage": false
  },
  "errors": null,
  "traceId": "00-..."
}
```

### 5.2. `GET /api/v1/companies/{id}`

**Response `200 OK` (`ApiResponse<CompanyDetailResponse>`):**

```json
{
  "success": true,
  "code": "SUCCESS",
  "message": "Lấy chi tiết doanh nghiệp thành công.",
  "data": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "Công ty TNHH Công nghệ Việt",
    "taxCode": "0101234567",
    "address": "Quận 1, TP. Hồ Chí Minh",
    "charterCapital": 15000000000,
    "establishedDate": "2018-05-10",
    "website": "https://congngheviet.vn",
    "lastInspectionAt": "2026-10-01T08:00:00Z",
    "isActive": true,
    "industries": ["CNTT", "Phần mềm"],
    "employeeCount": 2,
    "activeEmployeeCount": 2,
    "totalMonthlyPayroll": 62000000,
    "createdAtUtc": "2026-12-14T07:00:00Z",
    "updatedAtUtc": "2026-12-14T08:15:00Z"
  },
  "errors": null,
  "traceId": "00-..."
}
```

### 5.3. `POST /api/v1/companies`

**Request Body (`CreateCompanyRequest`):**

```json
{
  "name": "Công ty Cổ phần Hạ tầng Số IOC",
  "taxCode": "0319876543",
  "address": "Quận 7, TP. Hồ Chí Minh",
  "charterCapital": 50000000000,
  "establishedDate": "2021-03-15",
  "website": "https://ioc-infra.vn",
  "industries": ["Hạ tầng số", "IoT"]
}
```

**Response `201 Created`:**
- **Header:** `Location: /api/v1/companies/3fa85f64-5717-4562-b3fc-2c963f66afa6`
- **Body:** `ApiResponse<CompanyDetailResponse>` (`success: true`, `message: "Tạo doanh nghiệp thành công."`, `data: CompanyDetailResponse`)

### 5.4. `PUT /api/v1/companies/{id}`

**Request Body (`UpdateCompanyRequest`):**
*(Lưu ý: `taxCode` và `establishedDate` là định danh pháp lý cố định, không cho phép sửa qua endpoint cập nhật thông thường.)*

```json
{
  "name": "Công ty Cổ phần Hạ tầng Số IOC Việt Nam",
  "address": "TP. Thủ Đức, TP. Hồ Chí Minh",
  "charterCapital": 80000000000,
  "website": "https://ioc-infra.vn",
  "industries": ["Hạ tầng số", "IoT", "AI"]
}
```

**Response `200 OK`:** `ApiResponse<CompanyDetailResponse>` (`success: true`, `message: "Cập nhật doanh nghiệp thành công."`, `data: CompanyDetailResponse`)

### 5.5. `DELETE /api/v1/companies/{id}`

**Response `200 OK` (`ApiResponse<object>`):**

```json
{
  "success": true,
  "code": "SUCCESS",
  "message": "Xóa doanh nghiệp thành công.",
  "data": null,
  "errors": null,
  "traceId": "00-..."
}
```

---

## 6. Lộ trình hiện thực hợp đồng trong Phase 02

- **Buổi 12:** Khởi tạo `Ioc.Api`, tạo `CompaniesController` với routing và các endpoint cơ bản.
- **Buổi 13:** Hoàn thiện các Request/Response DTO, model binding (`[FromRoute]`, `[FromQuery]`, `[FromBody]`).
- **Buổi 14:** Thêm Middleware (request logging, correlation/trace ID, đo thời gian xử lý).
- **Buổi 15:** Kết nối DI + `ICompanyService` + cấu hình `appsettings.json` (`IOptions<T>`).
- **Buổi 16:** Áp dụng Validation & Data Annotations cho `CreateCompanyRequest`, `UpdateCompanyRequest`, query params.
- **Buổi 17:** Global Exception Handling trả về chuẩn `ProblemDetails` (RFC 9457).
- **Buổi 18:** Triển khai đầy đủ Pagination, Filtering, Sorting, Searching trên `GET /api/v1/companies`.
- **Buổi 19:** Tài liệu OpenAPI / Swagger UI / Scalar kèm XML comments & ví dụ response.
- **Buổi 20:** API Versioning (`/api/v1/...`) và rà soát toàn bộ bộ API theo hợp đồng này.
