
var companies = new List<Company>
{
    new(1, "Cong ty TNHH ABC1", "0101234567", "Lo A1, KCN VSIP", 120),
    new(1, "Cong ty TNHH ABC3", "0101234567", "Lo A1, KCN VSIP", 100),
    new(1, "Cong ty TNHH ABC4", "0101234567", "Lo A1, KCN VSIP", 160),
};



// Đọc input từ terminal
Console.Write("Nhap ten can tim: ");
string keyword = Console.ReadLine() ?? "";
// Duyệt danh sách (foreach tương tự for (var c in companies) trong Dart)
foreach (var c in companies)
{
   if(c.Name.Contains(keyword, StringComparison.CurrentCultureIgnoreCase))
    Console.WriteLine($"[{c.Id}] {c.Name} - {c.EmployeeCount} nhan vien");
}
    