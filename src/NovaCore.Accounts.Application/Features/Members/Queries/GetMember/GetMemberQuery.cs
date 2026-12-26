using NovaCore.Accounts.Application.Features.Members.DTOs;

namespace NovaCore.Accounts.Application.Features.Members.Queries.GetMember;

public sealed record GetMemberQuery(Guid Id) : IQuery<MemberDto>;
