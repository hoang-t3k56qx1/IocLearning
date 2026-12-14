using IocLearning.Models;

namespace IocLearning.Services;

// record DTO cho kết quả kiểm tra thuế/môi trường của 1 doanh nghiệp
public record InspectionResult(
    string TaxCode,
    string CompanyName,
    bool IsCompliant,
    string Note,
    int DurationMs
);

public static class TaxInspectionSimulator
{
    // Mô phỏng gọi HTTP API bên ngoài (tốn thời gian I/O ~500ms - 1000ms)
    public static async Task<InspectionResult> CheckSingleCompanyAsync(
        Company company,
        CancellationToken ct = default)
    {
        // Kiểm tra ngay nếu token đã bị hủy trước khi bắt đầu
        ct.ThrowIfCancellationRequested();

        // Giả lập độ trễ mạng khác nhau cho từng công ty (500ms -> 1000ms)
        int simulatedDelayMs = Random.Shared.Next(500, 1000);

        // Truyền `ct` vào Task.Delay: nếu quá timeout, Task.Delay dừng NGAY LẬP TỨC và ném TaskCanceledException
        await Task.Delay(simulatedDelayMs, ct);

        bool isCompliant = company.IsActive && company.ActiveEmployeeCount > 0;
        string note = isCompliant
            ? "Dat chuan thue & moi truong"
            : "Can ra soat (tam ngung hoac chua co nhan su)";

        return new InspectionResult(
            company.TaxCode,
            company.Name,
            isCompliant,
            note,
            simulatedDelayMs
        );
    }

    // Chạy kiểm tra SONG SONG tất cả doanh nghiệp bằng Task.WhenAll (tương đương Future.wait trong Dart)
    // Nếu có 3 công ty (mỗi công ty ~800ms), chạy tuần tự mất ~2400ms, còn Task.WhenAll chỉ mất ~800ms!
    public static async Task<InspectionResult[]> CheckAllParallelAsync(
        IReadOnlyList<Company> companies,
        CancellationToken ct = default)
    {
        IEnumerable<Task<InspectionResult>> tasks = companies
            .Select(c => CheckSingleCompanyAsync(c, ct));

        return await Task.WhenAll(tasks);
    }
}
