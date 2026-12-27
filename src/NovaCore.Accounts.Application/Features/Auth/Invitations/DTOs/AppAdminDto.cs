using NovaCore.Accounts.Domain.Auth.Enums;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations.DTOs;

public sealed record AppAdminDto(
    Guid Id,
    string Email,
    string Name,
    AccountStatus Status);
