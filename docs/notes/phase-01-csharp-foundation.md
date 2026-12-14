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
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **So sánh với Flutter / Dart:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 03 — Điều kiện, vòng lặp, method, tham số và giá trị trả về
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **So sánh với Flutter / Dart:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 04 — Class, object, property, constructor, access modifier
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **So sánh với Flutter / Dart:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 05 — OOP: encapsulation, inheritance, polymorphism, interface
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **So sánh với Flutter / Dart:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 06 — `Array`, `List`, `Dictionary`, `HashSet`
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **So sánh với Flutter / Dart:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 07 — Generics, `IEnumerable`, LINQ
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **So sánh với Flutter / Dart:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 08 — Exception, file, JSON serialization
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **So sánh với Flutter / Dart:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 09 — `async`/`await`, `Task`, `CancellationToken`
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **So sánh với Flutter / Dart:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 

## Buổi 10 — SOLID, interface, Dependency Injection
- **Ngày học:**
- **Kiến thức cốt lõi:**
- **So sánh với Flutter / Dart:**
- **Áp dụng vào IOC/ERP:**
- **3 điều rút ra / Vấn đề còn vướng:**
  1. 
  2. 
  3. 
