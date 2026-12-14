namespace Ioc.Api.Contracts.Companies;

/// <summary>
/// Model Binding từ Query String: GET /api/v1/companies?keyword=ioc&amp;onlyActive=true&amp;minCapital=10000000000
/// </summary>
public sealed class CompanyQueryRequest
{
    public string? Keyword { get; init; }
    public string? Industry { get; init; }
    public decimal? MinCapital { get; init; }
    public bool OnlyActive { get; init; }
}
