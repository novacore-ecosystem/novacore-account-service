using MongoDB.Driver;

using NovaCore.Accounts.Application.Abstractions.Tenancy;

namespace NovaCore.Accounts.Infrastructure.Tenancy;

/// <summary>
/// Keeps the outcome of tenant initialization runs in this service's own Mongo database
/// </summary>
public sealed class TenantInitHistory(IMongoDatabase database) : ITenantInitHistory
{
    private const string _collection = "tenant_init_runs";

    private IMongoCollection<TenantInitRun> Runs => database.GetCollection<TenantInitRun>(_collection);

    public async Task RecordAsync(
        Guid tenantId,
        bool succeeded,
        string? error,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var update = Builders<TenantInitRun>.Update
            .Set(x => x.LastStatus, succeeded ? "Succeeded" : "Failed")
            .Set(x => x.LastRunAt, now)
            .Set(x => x.LastError, succeeded ? null : error)
            .Inc(x => x.Runs, 1);
        if (succeeded)
            update = update.Set(x => x.LastSucceededAt, now);

        await Runs.UpdateOneAsync(
            x => x.TenantId == tenantId,
            update,
            new UpdateOptions { IsUpsert = true },
            ct);
    }

    public async Task<bool> HasSucceededAsync(
        Guid tenantId,
        CancellationToken ct = default)
    {
        return await Runs
            .Find(x => x.TenantId == tenantId && x.LastSucceededAt != null)
            .AnyAsync(ct);
    }

    public async Task<TenantInitRunInfo?> GetAsync(
        Guid tenantId,
        CancellationToken ct = default)
    {
        var run = await Runs
            .Find(x => x.TenantId == tenantId)
            .FirstOrDefaultAsync(ct);
        if (run is null) return null;

        return new TenantInitRunInfo(
            run.LastStatus,
            run.LastRunAt,
            run.LastSucceededAt,
            run.LastError,
            run.Runs);
    }

    private sealed class TenantInitRun
    {
        [MongoDB.Bson.Serialization.Attributes.BsonId]
        [MongoDB.Bson.Serialization.Attributes.BsonGuidRepresentation(MongoDB.Bson.GuidRepresentation.Standard)]
        public Guid TenantId { get; set; }
        public string LastStatus { get; set; } = string.Empty;
        public DateTime LastRunAt { get; set; }
        public DateTime? LastSucceededAt { get; set; }
        public string? LastError { get; set; }
        public int Runs { get; set; }
    }
}
