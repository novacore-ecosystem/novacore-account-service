using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.Accounts.Domain.Auth.ValueObjects;

namespace NovaCore.Accounts.UnitTests.Domain.Auth.Roles;

public sealed class RoleTests
{
    private static Role CreateRole(bool isStatic = false) => Role.Create(
        "Editor",
        RoleCode.Create("editor"),
        isStatic: isStatic,
        isDefault: true);

    [Fact]
    public void Create_KeepsFlags()
    {
        var role = CreateRole();

        role.IsDefault.ShouldBeTrue();
        role.IsStatic.ShouldBeFalse();
    }

    [Fact]
    public void Rename_StaticRole_StillAllowed()
    {
        var role = CreateRole(isStatic: true);

        role.Rename("Other");

        role.Name.ShouldBe("Other");
    }

    [Fact]
    public void SetFlags_SwitchesThem()
    {
        var role = CreateRole();

        role.SetDefault(false);
        role.SetStatic(true);

        role.IsDefault.ShouldBeFalse();
        role.IsStatic.ShouldBeTrue();
    }
}
