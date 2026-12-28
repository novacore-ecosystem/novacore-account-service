namespace NovaCore.Accounts.Persistence.Contexts.Members.Models;

internal sealed class MemberRow
{
    public Account Account { get; init; } = null!;
    public string DisplayName { get; init; } = string.Empty;
    public List<Guid> RoleIds { get; init; } = [];
}
