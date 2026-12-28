using NovaCore.Accounts.Application.Features.Members.DTOs;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Persistence.Contexts.Members.Mapping;
using NovaCore.Accounts.Persistence.Contexts.Members.Models;

namespace NovaCore.Accounts.Persistence.Contexts.Members.Repositories.Extensions;

internal static class MemberQueryExtensions
{
    /// <summary>
    /// Pairs every live account with its user
    /// </summary>
    /// <param name="dbContext">Accounts context</param>
    /// <returns>A query of members</returns>
    public static IQueryable<MemberRow> LiveMembers(this AccountsDbContext dbContext)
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
    /// Members whose login or name contains the text
    /// </summary>
    /// <param name="query">Members</param>
    /// <param name="search">Text, empty for all</param>
    /// <returns>The narrowed query</returns>
    public static IQueryable<MemberRow> WhereSearch(
        this IQueryable<MemberRow> query,
        string? search)
    {
        if (string.IsNullOrWhiteSpace(search)) return query;

        var pattern = $"%{search}%";
        return query.Where(x => EF.Functions.ILike(x.Account.Username, pattern)
            || EF.Functions.ILike(x.DisplayName, pattern));
    }

    /// <summary>
    /// Members of one team status
    /// </summary>
    /// <param name="query">Members</param>
    /// <param name="status">Status, null for all</param>
    /// <returns>The narrowed query</returns>
    public static IQueryable<MemberRow> WhereStatus(
        this IQueryable<MemberRow> query,
        MemberStatus? status)
    {
        if (status is not { } wanted) return query;

        var statuses = wanted.ToAccountStatuses();
        return query.Where(x => statuses.Contains(x.Account.Status));
    }

    /// <summary>
    /// Members holding a role
    /// </summary>
    /// <param name="query">Members</param>
    /// <param name="roleId">Role id, null for all</param>
    /// <returns>The narrowed query</returns>
    public static IQueryable<MemberRow> WhereRole(
        this IQueryable<MemberRow> query,
        Guid? roleId)
    {
        if (roleId is not { } role) return query;

        return query.Where(x => x.Account.Roles.Any(r => r.RoleId == role));
    }
}
