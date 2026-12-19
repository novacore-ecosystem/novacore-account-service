namespace NovaCore.Accounts.Application.Features.Users.DTOs;

public sealed record UserStatsDto(
    int Total,
    int Active,
    int Inactive,
    int Suspended,
    int Locked,
    int PendingVerification);
