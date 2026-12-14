# Plan Phase 06: Tích hợp hệ thống, Đóng gói & Triển khai MVP (Tuần 11–12 | Buổi 51–60)

> Ghi chú học tập tương ứng: [Notes Phase 06](../notes/phase-06-integration-deploy.md)  
> Quay lại: [Mục lục Docs](../README.md)

## Mục tiêu & Mốc nghiệm thu (Cuối tuần 12)

- Tích hợp giao tiếp bất đồng bộ qua RabbitMQ (Producer/Consumer, Retry, Dead-Letter Queue) và gọi REST API bên ngoài an toàn.
- Xây dựng API nền tảng cho bài toán đặc thù IOC: GIS (dữ liệu không gian/tọa độ) và IoT/time-series (tiếp nhận dữ liệu cảm biến).
- Đóng gói ứng dụng bằng Docker/Docker Compose, thiết lập CI/CD với GitHub Actions, logging/health check và bàn giao bản **IOC/ERP MVP**.

---

## Tuần 11 — Tích hợp hệ thống

| Buổi | Nội dung | Sản phẩm đầu ra | Trạng thái |
| :---: | :--- | :--- | :---: |
| 51 | RabbitMQ, exchange, queue, routing key | Producer gửi message | `[ ]` |
| 52 | Consumer, retry, dead-letter queue | Consumer xử lý message | `[ ]` |
| 53 | Tích hợp REST API bên ngoài, timeout, retry | Một tích hợp dịch vụ ngoài | `[ ]` |
| 54 | GIS: tọa độ, dữ liệu không gian, bản đồ | API dữ liệu hạ tầng có vị trí (`/api/v1/infrastructure`) | `[ ]` |
| 55 | IoT/time-series: tiếp nhận và tổng hợp dữ liệu | API tiếp nhận dữ liệu cảm biến mẫu | `[ ]` |

---

## Tuần 12 — Đóng gói, triển khai và hoàn thiện

| Buổi | Nội dung | Sản phẩm đầu ra | Trạng thái |
| :---: | :--- | :--- | :---: |
| 56 | Dockerfile, Docker Compose | Chạy API và database bằng Docker | `[ ]` |
| 57 | Linux, reverse proxy, Nginx/IIS, HTTPS | Môi trường triển khai thử | `[ ]` |
| 58 | CI/CD với GitHub Actions | Pipeline build và test | `[ ]` |
| 59 | Logging (Serilog), health check, backup, cấu hình môi trường | Checklist vận hành | `[ ]` |
| 60 | Kiểm thử tổng thể, hiệu năng, bảo mật, demo | Phiên bản **IOC/ERP MVP** | `[ ]` |

---

## Nguyên tắc IOC/ERP áp dụng ở Phase 06

- Tích hợp hệ thống ngoài bắt buộc có timeout, retry có kiểm soát và logging rõ ràng.
- Tách cấu hình theo môi trường (`Development` / `Staging` / `Production`), không hardcode secret trong Dockerfile hoặc repo.

## Checklist hoàn thành Phase 06

- [ ] Toàn bộ stack chạy lên được bằng `docker compose up`.
- [ ] GitHub Actions tự động build & chạy test khi push/PR.
- [ ] Hoàn thiện luồng nghiệp vụ mẫu đầu-cuối (Company → User → Ticket → Assign → Update → Audit → Notification → Dashboard).
- [ ] Đã hoàn thiện tài liệu vận hành và [Notes Phase 06](../notes/phase-06-integration-deploy.md).
