# Plan Phase 01: C# Nền tảng & Tư duy thiết kế (Tuần 1–2 | Buổi 01–10)

> Ghi chú học tập tương ứng: [Notes Phase 01](../notes/phase-01-csharp-foundation.md)  
> Quay lại: [Mục lục Docs](../README.md)

## Mục tiêu & Mốc nghiệm thu (Cuối tuần 2)

- Viết được chương trình C# quản lý dữ liệu đơn giản (doanh nghiệp/nhân sự trong KCN).
- Nắm vững OOP, Collections, LINQ, Exception, JSON serialization và `async`/`await`.
- Hiểu SOLID, interface và tư duy Dependency Injection trước khi bước vào ASP.NET Core.

---

## Tuần 1 — C# nền tảng cho lập trình viên Flutter

| Buổi | Nội dung | Sản phẩm đầu ra | Trạng thái |
| :---: | :--- | :--- | :---: |
| 01 | C# và .NET; SDK, Runtime, project, cấu trúc chương trình | Chạy project console đầu tiên (`IocLearning`), quản lý 3 doanh nghiệp cơ bản | `[x]` |
| 02 | Biến, kiểu dữ liệu, nullable, `string`, `DateTime` | Mô hình dữ liệu doanh nghiệp | `[x]` |
| 03 | Điều kiện, vòng lặp, method, tham số và giá trị trả về | Chương trình xử lý danh sách doanh nghiệp | `[x]` |
| 04 | Class, object, property, constructor, access modifier | Các class `Company`, `Employee` | `[x]` |
| 05 | OOP: encapsulation, inheritance, polymorphism, interface | Mô hình nghiệp vụ cơ bản | `[x]` |

### Chi tiết Buổi 01 (Điểm bắt đầu)
- Kiểm tra SDK: `dotnet --version`, `dotnet --list-sdks` (.NET 10 SDK).
- Bài tập mở đầu: Quản lý ít nhất 3 doanh nghiệp (`Id`, `Name`, `TaxCode`, `Address`, `EmployeeCount`) với các chức năng: in danh sách, tìm theo tên, lọc theo ngưỡng nhân viên, tính tổng số nhân viên.

---

## Tuần 2 — C# thực hành và tư duy thiết kế

| Buổi | Nội dung | Sản phẩm đầu ra | Trạng thái |
| :---: | :--- | :--- | :---: |
| 06 | `Array`, `List`, `Dictionary`, `HashSet` | Quản lý danh sách dữ liệu | `[x]` |
| 07 | Generics, `IEnumerable`, LINQ | Tìm kiếm và lọc doanh nghiệp | `[x]` |
| 08 | Exception, file, JSON serialization | Đọc/ghi dữ liệu JSON | `[x]` |
| 09 | `async`/`await`, `Task`, `CancellationToken` | Xử lý tác vụ bất đồng bộ | `[x]` |
| 10 | SOLID, interface, Dependency Injection | Tách service và abstraction | `[x]` |

---

## Checklist hoàn thành Phase 01

- [x] Hoàn thành đủ 10 buổi và commit Git theo từng buổi.
- [x] Giải thích được sự khác biệt cốt lõi giữa C#/.NET và Dart/Flutter ở các phần: null-safety, property, interface, LINQ vs Iterable, `Task` vs `Future`.
- [x] Đã review, refactor lại tên biến/class và tách service gọn gàng sau cuối tuần 2.
- [x] Đã ghi chú đầy đủ vào [Notes Phase 01](../notes/phase-01-csharp-foundation.md).
