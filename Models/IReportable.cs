namespace IocLearning.Models;

// Quy ước C#: tên interface luôn bắt đầu bằng chữ 'I'
// Bất kỳ class nào implement IReportable đều cam kết có method GenerateSummaryReport()
public interface IReportable
{
    string GenerateSummaryReport();
}
