using NovaCore.Accounts.Application.Abstractions.Persistence.Members;
using NovaCore.Accounts.Application.Features.Members.DTOs;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Members.Services;

public interface IMemberReadService
{
    /// <summary>
    /// Pages through members
    /// </summary>
    /// <param name="search">Part of the name or sign-in name</param>
    /// <param name="status">Status filter, or null for all</param>
    /// <param name="roleId">Role filter, or null for all</param>
    /// <param name="pageNumber">Page number</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of members</returns>
    Task<MemberPageDto> SearchAsync(
        string? search,
        MemberStatus? status,
        Guid? roleId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// Reads one member
    /// </summary>
    /// <param name="id">Member id</param>
    /// <returns>The member, or null</returns>
    Task<MemberDto?> GetAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Counts members by status
    /// </summary>
    /// <returns>The counts</returns>
    Task<MemberStatsDto> GetStatsAsync(CancellationToken ct = default);
}
