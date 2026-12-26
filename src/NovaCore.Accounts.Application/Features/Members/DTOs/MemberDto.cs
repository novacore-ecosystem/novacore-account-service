namespace NovaCore.Accounts.Application.Features.Members.DTOs;

public sealed record MemberDto(
    Guid Id,
    string Name,
    string Email,
    MemberStatus Status,
    Guid[] RoleIds,
    string[] ExtraPermissions,
    DateTime? LastSignInAt,
    DateTime CreatedAt);

public sealed record MemberPageDto(
    MemberDto[] Items,
    int Total,
    int PageNumber,
    int PageSize);

public sealed record MemberStatsDto(
    int Total,
    int Active,
    int Pending,
    int Invited,
    int Disabled);
