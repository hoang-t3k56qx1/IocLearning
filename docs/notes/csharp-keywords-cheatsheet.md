# Sổ tay Từ khóa C# Hiện đại (So sánh với Dart / Flutter)

> Ghi chú tra cứu nhanh khi đọc/soi mã nguồn trong `Ioc.Api`.  
> Quay lại: [Mục lục Docs](../README.md)

---

## 1. `sealed` — Niêm phong (cấm kế thừa)
- **Ý nghĩa:** Không cho phép class/record khác kế thừa (`:`).
- **Dùng khi nào:** Controller (`CompaniesController`), Service (`CompanyService`), Middleware, DTO — những class không thiết kế để làm lớp cha.
- **Lợi ích:** Rõ ý đồ thiết kế + trình biên dịch .NET JIT tối ưu lời gọi hàm nhanh hơn (*devirtualization*).
- **So với Dart:** Giống `final class` trong Dart 3 (không phải `sealed class` của Dart 3).

## 2. `record` — Kiểu dữ liệu bất biến theo giá trị
- **Ý nghĩa:** Dùng cho Request/Response DTO (`CreateCompanyRequest`, `ApiResponse<T>`, `ServiceResult<T>`).
- **Tự sinh sẵn:**
  1. Constructor + property chỉ đọc (`init`).
  2. So sánh `==` theo **giá trị từng field** (khác `class` so sánh địa chỉ vùng nhớ).
  3. `ToString()` in rõ toàn bộ field để debug/log.
  4. Biểu thức `with` để copy và sửa 1 vài trường (`dto1 with { Name = "Mới" }`).
- **So với Dart:** Giống `@freezed` + `Equatable` trong Flutter nhưng tích hợp sẵn trong C#, không cần `build_runner`.

## 3. `init` — Chỉ gán lúc khởi tạo
- **Ví dụ:** `public Guid Id { get; init; }`
- **Ý nghĩa:** Cho phép gán khi khởi tạo bằng object initializer `{ Id = ..., TaxCode = ... }`, sau đó khóa cứng chỉ đọc.
- **So với Dart:** Tương đương `final` field gán qua constructor.

## 4. `abstract` — Lớp khuôn cha
- **Ý nghĩa:** Không thể `new` trực tiếp, chỉ để lớp con kế thừa và dùng chung logic (VD: `ApiControllerBase`).
- **So với Dart:** Giống hệt `abstract class`.

## 5. `static`, `const`, `readonly`
- **`static class`:** Class tiện ích không có trạng thái, không thể `new` (VD: `CompanyMappings`, `ApiErrorCodes`).
- **`const`:** Hằng số biết ngay lúc biên dịch (giống `const` trong Dart).
- **`readonly`:** Field chỉ gán 1 lần lúc tạo object rồi không đổi nữa (giống `final` trong Dart, VD: `private readonly SemaphoreSlim _gate = new(1, 1);`).

## 6. Primary Constructor (C# 12+)
- **Ví dụ:** `public sealed class CompaniesController(ICompanyService companyService) : ApiControllerBase`
- **Ý nghĩa:** Khai báo tham số constructor ngay trên dòng tên class, bỏ bớt boilerplate khai báo field `private readonly` và gán thủ công.

## 7. `=>` & `is null` / `is not null`
- **`=>`:** Viết gọn hàm/property có 1 biểu thức trả về (giống `=>` trong Dart).
- **`is null` / `is not null`:** Chuẩn kiểm tra null an toàn trong C# hiện đại (không bị ảnh hưởng nếu class nạp chồng toán tử `==`).
