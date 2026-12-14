# Plan Phase 04: Authentication, Authorization & Bảo mật (Tuần 7–8 | Buổi 31–40)

> Ghi chú học tập tương ứng: [Notes Phase 04](../notes/phase-04-auth-security.md)  
> Quay lại: [Mục lục Docs](../README.md)

## Mục tiêu & Mốc nghiệm thu (Cuối tuần 8)

- Xây dựng luồng đăng nhập an toàn với Password Hashing, JWT Access Token và Refresh Token (rotation, revoke).
- Triển khai phân quyền nhiều lớp cho hệ thống doanh nghiệp: Role-based, Permission-based, Policy-based và Data-level authorization.
- Có Audit Log ghi nhận thao tác quan trọng và áp dụng các biện pháp bảo mật API cơ bản (CORS, Rate Limiting, OWASP).

---

## Tuần 7 — Authentication và JWT

| Buổi | Nội dung | Sản phẩm đầu ra | Trạng thái |
| :---: | :--- | :--- | :---: |
| 31 | User, password hashing, bảo quản thông tin đăng nhập | Mô hình `User` an toàn | `[ ]` |
| 32 | Luồng đăng nhập và xác thực | API `/api/v1/auth/login` | `[ ]` |
| 33 | JWT access token, claims, expiry | Phát hành access token | `[ ]` |
| 34 | Refresh token, rotation, revoke | Luồng `/api/v1/auth/refresh` | `[ ]` |
| 35 | Role-based authorization | Phân quyền theo vai trò | `[ ]` |

---

## Tuần 8 — Authorization và bảo mật

| Buổi | Nội dung | Sản phẩm đầu ra | Trạng thái |
| :---: | :--- | :--- | :---: |
| 36 | Permission-based authorization | Quyền theo chức năng | `[ ]` |
| 37 | Policy-based authorization | Policy cho endpoint | `[ ]` |
| 38 | Data-level authorization / phạm vi dữ liệu | Người dùng chỉ xem dữ liệu được phép | `[ ]` |
| 39 | Audit log, lịch sử thay đổi | Ghi nhận thao tác | `[ ]` |
| 40 | CORS, rate limiting, OWASP API Security | Checklist bảo mật API | `[ ]` |

---

## Nguyên tắc IOC/ERP áp dụng ở Phase 04

- Phân biệt rõ **Authentication** (người dùng là ai) và **Authorization** (được phép làm gì, trên dữ liệu nào).
- Không chỉ phân quyền theo Role; kết hợp Permission và phạm vi dữ liệu (ví dụ theo Company/Department).
- Mọi thao tác quan trọng đều cần Audit Log; không commit secret/JWT signing key lên Git.

## Checklist hoàn thành Phase 04

- [ ] Luồng Login → Access Token → Refresh Token Rotation → Revoke hoạt động đúng.
- [ ] Kiểm thử được cả trường hợp hợp lệ (200), chưa đăng nhập (401) và không đủ quyền / sai phạm vi dữ liệu (403).
- [ ] Đã ghi nhận audit log và hoàn thiện checklist OWASP API Security.
- [ ] Đã cập nhật [Notes Phase 04](../notes/phase-04-auth-security.md).
