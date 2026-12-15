using System.ComponentModel.DataAnnotations;

namespace Ioc.Api.Contracts.Companies;

/// <summary>
/// Model Binding từ Query String kèm Validation:
/// GET /api/v1/companies?keyword=ioc&amp;onlyActive=true&amp;minCapital=10000000000
/// </summary>
public sealed class CompanyQueryRequest
{
    [StringLength(100, ErrorMessage = "Từ khóa tìm kiếm tối đa 100 ký tự.")]
    public string? Keyword { get; init; }

    [StringLength(80, ErrorMessage = "Tên ngành nghề lọc tối đa 80 ký tự.")]
    public string? Industry { get; init; }

    [Range(typeof(decimal), "0", "1000000000000000", ErrorMessage = "Vốn điều lệ tối thiểu không được âm.")]
    public decimal? MinCapital { get; init; }

    public bool OnlyActive { get; init; }
}
