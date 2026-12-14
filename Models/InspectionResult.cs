namespace IocLearning.Models;

// Chuyển InspectionResult về Models/ để cả Abstractions và Services đều dùng chung mà không phụ thuộc ngược nhau
public record InspectionResult(
    string TaxCode,
    string CompanyName,
    bool IsCompliant,
    string Note,
    int DurationMs
);
