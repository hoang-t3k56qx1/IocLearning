# Plan Phase 03: Cơ sở dữ liệu, SQL & Entity Framework Core (Tuần 5–6 | Buổi 21–30)

> Ghi chú học tập tương ứng: [Notes Phase 03](../notes/phase-03-database-efcore.md)  
> Quay lại: [Mục lục Docs](../README.md)

## Mục tiêu & Mốc nghiệm thu (Cuối tuần 6)

- Thiết kế được CSDL quan hệ chuẩn hóa cho bài toán IOC/ERP và viết thành thạo truy vấn SQL.
- Kết nối ASP.NET Core Web API với **PostgreSQL** (local/Docker trên macOS Apple Silicon) qua **Entity Framework Core 10**.
- Quản lý quan hệ `Company`–`Department`–`Employee`, migration, seeding, query tối ưu và transaction/concurrency.

---

## Tuần 5 — Cơ sở dữ liệu và SQL

| Buổi | Nội dung | Sản phẩm đầu ra | Trạng thái |
| :---: | :--- | :--- | :---: |
| 21 | Thiết kế bảng, PK, FK, constraint, normalization | ERD bản đầu | `[ ]` |
| 22 | SQL `SELECT`, `INSERT`, `UPDATE`, `DELETE` | Script CRUD | `[ ]` |
| 23 | `JOIN`, `GROUP BY`, aggregate, subquery | Truy vấn báo cáo | `[ ]` |
| 24 | Transaction, ACID, isolation cơ bản | Luồng cập nhật dữ liệu an toàn | `[ ]` |
| 25 | Index, execution plan, tối ưu truy vấn | Truy vấn được phân tích và tối ưu | `[ ]` |

---

## Tuần 6 — Entity Framework Core

| Buổi | Nội dung | Sản phẩm đầu ra | Trạng thái |
| :---: | :--- | :--- | :---: |
| 26 | `DbContext`, `DbSet`, entity configuration | Kết nối API với database | `[ ]` |
| 27 | One-to-one, one-to-many, many-to-many | Quan hệ `Company`–`Department`–`Employee` | `[ ]` |
| 28 | Migration, seeding, quản lý schema | Database có migration | `[ ]` |
| 29 | LINQ, `Include`, projection, query dữ liệu | API đọc dữ liệu liên kết | `[ ]` |
| 30 | Tracking, no-tracking, transaction, concurrency | CRUD có kiểm soát | `[ ]` |

---

## Nguyên tắc IOC/ERP áp dụng ở Phase 03

- Dữ liệu phải có định danh rõ ràng và quan hệ nhất quán (PK/FK/Constraint).
- Dùng `AsNoTracking()` và projection sang DTO cho các truy vấn chỉ đọc.
- Không commit connection string chứa mật khẩu thật lên Git (dùng User Secrets / biến môi trường).

## Checklist hoàn thành Phase 03

- [ ] Có ERD và script SQL cho các bảng cốt lõi.
- [ ] API chạy ổn định trên PostgreSQL với EF Core Migration & Seeding.
- [ ] Phân biệt được lúc nào cần `Include`, lúc nào nên dùng `Select` projection và `AsNoTracking()`.
- [ ] Đã cập nhật [Notes Phase 03](../notes/phase-03-database-efcore.md).
