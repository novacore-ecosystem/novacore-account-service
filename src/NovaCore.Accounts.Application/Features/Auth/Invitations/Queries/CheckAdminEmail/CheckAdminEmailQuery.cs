using NovaCore.Accounts.Application.Features.Auth.Invitations.DTOs;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Queries.CheckAdminEmail;

public sealed record CheckAdminEmailQuery(
    Guid AppId,
    string Email) : IQuery<AdminEmailState>;
