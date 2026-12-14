namespace Ioc.Api.Contracts.Companies;

public sealed record CreateCompanyRequest(
    string Name,
    string TaxCode,
    string Address,
    decimal CharterCapital,
    DateOnly EstablishedDate,
    string? Website = null,
    IReadOnlyList<string>? Industries = null);
