namespace NovaCore.Accounts.Application.Abstractions.Tenancy;

public sealed record TenantInitRunInfo(
    string LastStatus,
    DateTime LastRunAt,
    DateTime? LastSucceededAt,
    string? LastError,
    int Runs);
