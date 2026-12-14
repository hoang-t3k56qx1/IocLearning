namespace IocLearning.Models;

// GENERICS (<T>): viết 1 lần, dùng lại cho mọi kiểu dữ liệu (PagedResult<Company>, PagedResult<Employee>...)
// Sang Phase 02 (ASP.NET Core Web API), kiểu PagedResult<T> này là chuẩn chung cho mọi API phân trang!
public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
