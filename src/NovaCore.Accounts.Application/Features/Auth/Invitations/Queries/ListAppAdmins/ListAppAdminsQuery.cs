using NovaCore.Accounts.Application.Features.Auth.Invitations.DTOs;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Queries.ListAppAdmins;

public sealed record ListAppAdminsQuery(Guid AppId) : IQuery<AppAdminDto[]>;
