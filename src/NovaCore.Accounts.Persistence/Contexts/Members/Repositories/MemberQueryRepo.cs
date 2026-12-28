using NovaCore.Accounts.Application.Abstractions.Persistence.Members;
using NovaCore.Accounts.Application.Features.Members.DTOs;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Persistence.Contexts.Members.Mapping;
using NovaCore.Accounts.Persistence.Contexts.Members.Repositories.Extensions;

namespace NovaCore.Accounts.Persistence.Contexts.Members.Repositories;

public sealed class MemberQueryRepo(
    AccountsDbContext dbContext) : IMemberQueryRepository, IPersistenceService
{
    public async Task<MemberPageDto> SearchAsync(
        string? search,
        MemberStatus? status,
        Guid? roleId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = dbContext
            .LiveMembers()
            .WhereSearch(search)
            .WhereStatus(status)
            .WhereRole(roleId);

        var total = await query.CountAsync(ct);
        var page = await query
            .OrderBy(x => x.DisplayName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new MemberPageDto(
            [.. page.Select(x => x.ToDto())],
            total,
            pageNumber,
            pageSize);
    }

    public async Task<MemberDto?> GetAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var found = await dbContext
            .LiveMembers()
            .Where(x => x.Account.Id == id)
            .FirstOrDefaultAsync(ct);

        return found?.ToDto();
    }

    public async Task<MemberStatsDto> GetStatsAsync(CancellationToken ct = default)
    {
        var counts = await dbContext
            .LiveMembers()
            .GroupBy(x => x.Account.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, ct);

        var disabled = MemberStatus.Disabled
            .ToAccountStatuses()
            .Sum(x => counts.GetValueOrDefault(x));

        return new MemberStatsDto(
            counts.Values.Sum(),
            counts.GetValueOrDefault(AccountStatus.Active),
            counts.GetValueOrDefault(AccountStatus.PendingApproval),
            counts.GetValueOrDefault(AccountStatus.Invited),
            disabled);
    }
}
