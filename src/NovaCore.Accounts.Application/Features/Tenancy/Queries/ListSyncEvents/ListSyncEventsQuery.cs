namespace NovaCore.Accounts.Application.Features.Tenancy.Queries.ListSyncEvents;

public sealed record ListSyncEventsQuery(Guid TenantId) : IQuery<SyncEventDto[]>;

public sealed record SyncEventDto(
    string Code,
    string? LastStatus,
    DateTime? LastRunAt,
    DateTime? LastSucceededAt,
    string? LastError,
    int Runs);
