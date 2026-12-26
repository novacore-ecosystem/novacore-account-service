using NovaCore.Accounts.Application.Abstractions.Persistence.Members;
using NovaCore.Accounts.Application.Features.Members.DTOs;
using NovaCore.Accounts.Domain.Auth.Enums;

namespace NovaCore.Accounts.Persistence.Contexts.Members.Read;

public sealed class MemberReadService(
    AccountsDbContext dbContext) : IMemberReadService, IPersistenceService
{
    private static readonly AccountStatus[] _disabledStatuses =
    [
        AccountStatus.Inactive,
        AccountStatus.Locked,
        AccountStatus.Suspended,
    ];

    public async Task<MemberPageDto> SearchAsync(
        string? search,
        MemberStatus? status,
        Guid? roleId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = Members();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search}%";
            query = query.Where(x => EF.Functions.ILike(x.Account.Username, pattern)
                || EF.Functions.ILike(x.DisplayName, pattern));
        }

        if (status is { } wanted)
            query = FilterByStatus(query, wanted);

        if (roleId is { } role)
            query = query.Where(x => x.Account.Roles.Any(r => r.RoleId == role));

        var total = await query.CountAsync(ct);
        var page = await query
            .OrderBy(x => x.DisplayName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new MemberPageDto(
            [.. page.Select(ToDto)],
            total,
            pageNumber,
            pageSize);
    }

    public async Task<MemberDto?> GetAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var found = await Members()
            .Where(x => x.Account.Id == id)
            .FirstOrDefaultAsync(ct);

        return found is null ? null : ToDto(found);
    }

    public async Task<MemberStatsDto> GetStatsAsync(CancellationToken ct = default)
    {
        var counts = await Members()
            .GroupBy(x => x.Account.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, ct);

        var disabled = _disabledStatuses.Sum(x => counts.GetValueOrDefault(x));

        return new MemberStatsDto(
            counts.Values.Sum(),
            counts.GetValueOrDefault(AccountStatus.Active),
            counts.GetValueOrDefault(AccountStatus.PendingApproval),
            counts.GetValueOrDefault(AccountStatus.Invited),
            disabled);
    }

    /// <summary>
    /// Pairs every live account with its user
    /// </summary>
    /// <returns>A query of members</returns>
    private IQueryable<MemberRow> Members()
        => dbContext.Accounts
            .AsNoTracking()
            .Where(x => x.Status != AccountStatus.Deleted)
            .Join(
                dbContext.Users.AsNoTracking().Where(x => !x.IsDeleted),
                account => account.Id,
                user => user.Id,
                (account, user) => new MemberRow
                {
                    Account = account,
                    DisplayName = user.DisplayName,
                    RoleIds = account.Roles.Select(r => r.RoleId).ToList(),
                });

    /// <summary>
    /// Narrows members to one team status
    /// </summary>
    /// <param name="query">Members</param>
    /// <param name="status">Wanted status</param>
    /// <returns>The narrowed query</returns>
    private static IQueryable<MemberRow> FilterByStatus(
        IQueryable<MemberRow> query,
        MemberStatus status)
        => status switch
        {
            MemberStatus.Active => query.Where(x => x.Account.Status == AccountStatus.Active),
            MemberStatus.Pending => query.Where(x => x.Account.Status == AccountStatus.PendingApproval),
            MemberStatus.Invited => query.Where(x => x.Account.Status == AccountStatus.Invited),
            _ => query.Where(x => _disabledStatuses.Contains(x.Account.Status)),
        };

    private static MemberDto ToDto(MemberRow row)
        => new(
            row.Account.Id,
            row.DisplayName,
            row.Account.Email.Value,
            ToStatus(row.Account.Status),
            [.. row.RoleIds],
            [],
            row.Account.LastLoginAt,
            row.Account.CreatedAt);

    private static MemberStatus ToStatus(AccountStatus status)
        => status switch
        {
            AccountStatus.Active => MemberStatus.Active,
            AccountStatus.PendingApproval => MemberStatus.Pending,
            AccountStatus.Invited => MemberStatus.Invited,
            _ => MemberStatus.Disabled,
        };

    private sealed class MemberRow
    {
        public Account Account { get; init; } = null!;
        public string DisplayName { get; init; } = string.Empty;
        public List<Guid> RoleIds { get; init; } = [];
    }
}
