using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.Accounts.Domain.Auth.ValueObjects;

namespace NovaCore.Accounts.UnitTests.Domain.Auth.Roles;

public sealed class RoleTests
{
    private static Role CreateRole(bool isStatic = false) => Role.Create(
        "Editor",
        RoleCode.Create("editor"),
        isStatic: isStatic,
        isPublic: true,
        isDefault: true);

    [Fact]
    public void Create_KeepsFlags()
    {
        var role = CreateRole();

        role.IsPublic.ShouldBeTrue();
        role.IsDefault.ShouldBeTrue();
        role.IsStatic.ShouldBeFalse();
    }

    [Fact]
    public void Rename_StaticRole_Throws()
        => Should.Throw<Exception>(() => CreateRole(isStatic: true).Rename("Other"));

    [Fact]
    public void UpdateDescription_StaticRole_Throws()
        => Should.Throw<Exception>(() => CreateRole(isStatic: true).UpdateDescription("Text"));

    [Fact]
    public void Rename_NormalRole_ChangesName()
    {
        var role = CreateRole();

        role.Rename("Other");

        role.Name.ShouldBe("Other");
    }
}
