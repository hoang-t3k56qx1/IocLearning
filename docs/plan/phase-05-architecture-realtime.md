# Plan Phase 05: Kiến trúc, Kiểm thử, Cache, Job & Realtime (Tuần 9–10 | Buổi 41–50)

> Ghi chú học tập tương ứng: [Notes Phase 05](../notes/phase-05-architecture-realtime.md)  
> Quay lại: [Mục lục Docs](../README.md)

## Mục tiêu & Mốc nghiệm thu (Cuối tuần 10)

- Tổ chức lại solution theo **Modular Monolith + Clean Architecture** ở mức vừa đủ (`Api`, `Domain`, `Application`, `Infrastructure`, `Contracts`, `Tests`).
- Biết áp dụng Repository/Unit of Work, CQRS/MediatR có cân nhắc trade-off và viết Unit Test với xUnit.
- Bổ sung các thành phần vận hành thực tế của IOC/ERP: Redis Cache, Hangfire Background Jobs, SignalR Realtime, Upload File và Dashboard/KPI API.

---

## Tuần 9 — Kiến trúc và kiểm thử

| Buổi | Nội dung | Sản phẩm đầu ra | Trạng thái |
| :---: | :--- | :--- | :---: |
| 41 | Clean Architecture và Modular Monolith | Tổ chức lại solution | `[ ]` |
| 42 | Repository và Unit of Work: khi nào nên dùng | Abstraction truy cập dữ liệu phù hợp | `[ ]` |
| 43 | CQRS và MediatR: khái niệm, trade-off | Một use case tách command/query | `[ ]` |
| 44 | Mapping và validation ở Application | Luồng xử lý nghiệp vụ rõ ràng | `[ ]` |
| 45 | xUnit, mocking, unit test | Bộ unit test đầu tiên | `[ ]` |

---

## Tuần 10 — Cache, background job và realtime

| Buổi | Nội dung | Sản phẩm đầu ra | Trạng thái |
| :---: | :--- | :--- | :---: |
| 46 | Redis và cache strategy | Cache dữ liệu tra cứu | `[ ]` |
| 47 | Hangfire và background jobs | Job tổng hợp dữ liệu định kỳ | `[ ]` |
| 48 | SignalR và realtime | Thông báo trạng thái ticket realtime | `[ ]` |
| 49 | Upload/download file và lưu trữ | API quản lý tệp đính kèm | `[ ]` |
| 50 | Dashboard, KPI, aggregate API | API `/api/v1/dashboard/overview` | `[ ]` |

---

## Nguyên tắc IOC/ERP áp dụng ở Phase 05

- Chưa tách Microservices sớm; hoàn thiện Modular Monolith trước.
- Tác vụ nặng hoặc chạy định kỳ đưa sang Background Job (Hangfire).
- Dashboard dùng API tổng hợp (aggregate), không tải dữ liệu thô về client rồi mới tính.

## Checklist hoàn thành Phase 05

- [ ] Solution tách lớp rõ ràng, luồng `API → Application → Domain/Infrastructure → DB` thông suốt.
- [ ] Unit tests chạy pass bằng `dotnet test`.
- [ ] Redis, Hangfire, SignalR và Dashboard API chạy ổn định trên máy local.
- [ ] Đã cập nhật [Notes Phase 05](../notes/phase-05-architecture-realtime.md).
