record Company(
    Guid Id,
    string Name,
    string TaxCode,
    string Address,
    int EmployeeCount,
    decimal CharterCapital,       // Tiền tệ/vốn -> luôn dùng decimal
    DateOnly EstablishedDate,     // Chỉ ngày -> dùng DateOnly
    string? Website,              // Nullable reference type
    DateTime? LastInspectionAt,   // Nullable value type (UTC)
    bool IsActive
);