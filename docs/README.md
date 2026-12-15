# Tài liệu học tập Backend ASP.NET Core (IOC/ERP)

Thư mục `docs/` tách biệt rõ **Kế hoạch học tập (`plan/`)** và **Ghi chú kiến thức (`notes/`)** dựa trên lộ trình gốc [BACKEND_IOC_ERP_ROADMAP.md](../BACKEND_IOC_ERP_ROADMAP.md).

## Cấu trúc thư mục

```text
docs/
├── README.md                              # Tổng quan & theo dõi tiến độ
├── plan/                                  # Kế hoạch học, mục tiêu, checklist nghiệm thu
│   ├── phase-01-csharp-foundation.md      # Tuần 1–2 (Buổi 01–10)
│   ├── phase-02-aspnet-webapi.md          # Tuần 3–4 (Buổi 11–20)
│   ├── phase-03-database-efcore.md        # Tuần 5–6 (Buổi 21–30)
│   ├── phase-04-auth-security.md          # Tuần 7–8 (Buổi 31–40)
│   ├── phase-05-architecture-realtime.md  # Tuần 9–10 (Buổi 41–50)
│   └── phase-06-integration-deploy.md     # Tuần 11–12 (Buổi 51–60)
└── notes/                                 # Ghi chú kiến thức, so sánh Flutter/Dart, bài học rút ra
    ├── phase-01-csharp-foundation.md
    ├── phase-02-aspnet-webapi.md
    ├── phase-03-database-efcore.md
    ├── phase-04-auth-security.md
    ├── phase-05-architecture-realtime.md
    ├── phase-06-integration-deploy.md
    ├── csharp-keywords-cheatsheet.md      # Tra cứu nhanh từ khóa C# (sealed, record, init...)
    └── phase-01-02-master-review.md       # Tổng hợp lý thuyết & kiến trúc ôn tập Phase 01–02
```

## Tổng quan tiến độ 12 tuần (60 buổi)

| Giai đoạn | Tuần | Buổi | Chủ đề chính | Plan | Notes | Trạng thái |
| :--- | :---: | :---: | :--- | :--- | :--- | :---: |
| **Phase 01** | 1–2 | 01–10 | C# nền tảng & Tư duy thiết kế | [Plan](plan/phase-01-csharp-foundation.md) | [Notes](notes/phase-01-csharp-foundation.md) | `[x]` 10/10 |
| **Phase 02** | 3–4 | 11–20 | ASP.NET Core Web API & Thiết kế API | [Plan](plan/phase-02-aspnet-webapi.md) | [Notes](notes/phase-02-aspnet-webapi.md) | `[x]` 10/10 |
| **Phase 03** | 5–6 | 21–30 | Cơ sở dữ liệu, SQL & Entity Framework Core | [Plan](plan/phase-03-database-efcore.md) | [Notes](notes/phase-03-database-efcore.md) | `[ ]` 0/10 |
| **Phase 04** | 7–8 | 31–40 | Authentication, Authorization & Bảo mật | [Plan](plan/phase-04-auth-security.md) | [Notes](notes/phase-04-auth-security.md) | `[ ]` 0/10 |
| **Phase 05** | 9–10 | 41–50 | Kiến trúc, Kiểm thử, Cache, Job & Realtime | [Plan](plan/phase-05-architecture-realtime.md) | [Notes](notes/phase-05-architecture-realtime.md) | `[ ]` 0/10 |
| **Phase 06** | 11–12 | 51–60 | Tích hợp hệ thống, Đóng gói & Triển khai MVP | [Plan](plan/phase-06-integration-deploy.md) | [Notes](notes/phase-06-integration-deploy.md) | `[ ]` 0/10 |

## Nhịp học chuẩn mỗi buổi (3–4 giờ)

- **45 phút:** Học lý thuyết và đọc tài liệu.
- **90 phút:** Code theo ví dụ và áp dụng vào dự án IOC/ERP.
- **60 phút:** Tự làm bài tập, không nhìn lời giải ngay.
- **15–30 phút:** Kiểm thử, ghi chú vào `docs/notes/`, cập nhật trạng thái trong `docs/plan/` và commit Git.

## Definition of Done (mỗi buổi)

- [ ] Đọc và hiểu phần lý thuyết.
- [ ] Tự viết lại được code mẫu.
- [ ] Hoàn thành bài tập áp dụng vào IOC/ERP.
- [ ] Chạy thử và kiểm tra kết quả.
- [ ] Ghi lại ít nhất 3 điều đã học hoặc vấn đề còn vướng trong `docs/notes/`.
- [ ] Commit mã nguồn lên Git.
