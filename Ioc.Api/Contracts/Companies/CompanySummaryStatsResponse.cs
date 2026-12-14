namespace Ioc.Api.Contracts.Companies;

public sealed record CompanySummaryStatsResponse(
    int TotalCompanies,
    int ActiveCompanies,
    int SuspendedCompanies,
    int TotalEmployees,
    decimal TotalCharterCapital);
