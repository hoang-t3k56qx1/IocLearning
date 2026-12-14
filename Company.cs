// Tạo kiểu dữ liệu nhanh bằng record (gần giống data class / freezed class bất biến)
// hoặc dùng class thông thường với auto-property { get; set; }
record Company(int Id, string Name, string TaxCode, string Address, int EmployeeCount);