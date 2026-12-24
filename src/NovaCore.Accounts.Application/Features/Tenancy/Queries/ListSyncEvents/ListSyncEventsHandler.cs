using NovaCore.Accounts.Application.Abstractions.Tenancy;

namespace NovaCore.Accounts.Application.Features.Tenancy.Queries.ListSyncEvents;

public sealed class ListSyncEventsHandler(
    ITenantInitHistory history) : IQueryHandler<ListSyncEventsQuery, SyncEventDto[]>
{
    public const string TenantInitializeCode = "tenant-initialize";

    public async Task<SyncEventDto[]> Handle(
        ListSyncEventsQuery request,
        CancellationToken ct = default)
    {
        var run = await history.GetAsync(request.TenantId, ct);
        var item = new SyncEventDto(
            TenantInitializeCode,
            run?.LastStatus,
            run?.LastRunAt,
            run?.LastSucceededAt,
            run?.LastError,
            run?.Runs ?? 0);

        return [item];
    }
}
