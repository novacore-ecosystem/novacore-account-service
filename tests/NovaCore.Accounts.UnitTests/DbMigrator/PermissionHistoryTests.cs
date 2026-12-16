using NovaCore.BuildingBlock.Migration;
using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.History;
using NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.Models;

namespace NovaCore.Accounts.UnitTests.DbMigrator;

public sealed class PermissionHistoryTests
{
    private static PermissionEntry Entry(string key) => new(
        key,
        "g",
        ["Role"]);

    private static PermissionHistoryFile File(
        string name,
        string[] added,
        string[] removed) => new(
            name,
            [.. added.Select(Entry)],
            removed);

    [Fact]
    public void Fold_FilesApplyInNameOrder()
    {
        var later = File(
            "20261213000000_b.json",
            [],
            ["a"]);
        var earlier = File(
            "20261212000000_a.json",
            ["a", "b"],
            []);

        var catalog = PermissionCatalogFolder.Fold([later, earlier]);

        catalog.Present.Keys.ShouldBe(["b"]);
        catalog.Removed.ShouldBe(["a"]);
    }

    [Fact]
    public void Fold_RemovedThenAddedAgain_IsPresentAndNotRemoved()
    {
        var catalog = PermissionCatalogFolder.Fold(
        [
            File("20261212000000_a.json", ["a"], []),
            File("20261213000000_b.json", [], ["a"]),
            File("20261214000000_c.json", ["a"], []),
        ]);

        catalog.Present.ShouldContainKey("a");
        catalog.Removed.ShouldBeEmpty();
    }

    [Fact]
    public void Verify_MissingFromHistory_Throws()
    {
        var catalog = PermissionCatalogFolder.Fold([File(
            "20261212000000_a.json",
            ["a"],
            [])]);

        var error = Should.Throw<InvalidOperationException>(() => PermissionCatalogVerifier.Verify(
            catalog,
            ["a", "new"]));

        error.Message.ShouldContain("new");
    }

    [Fact]
    public void Verify_NotDeclaredInCode_Throws()
    {
        var catalog = PermissionCatalogFolder.Fold([File(
            "20261212000000_a.json",
            ["a", "gone"],
            [])]);

        Should.Throw<InvalidOperationException>(() => PermissionCatalogVerifier.Verify(
            catalog,
            ["a"]));
    }

    [Fact]
    public void Loader_RejectsBadFileName()
    {
        var directory = Directory.CreateTempSubdirectory().FullName;
        System.IO.File.WriteAllText(
            Path.Combine(directory, "oops.seed.json"),
            "{}");

        Should.Throw<InvalidOperationException>(() => PermissionHistoryLoader.Load(directory));
    }

    [Fact]
    public void ShippedHistory_MatchesDeclaredPermissions()
    {
        var folder = PermissionHistoryLoader.SeedsFolder;
        var catalog = PermissionCatalogFolder.Fold(
            PermissionHistoryLoader.Load(folder));
        var declared = typeof(AccountsPermissions)
            .GetNestedTypes()
            .SelectMany(x => x.GetFields())
            .Where(x => x.IsLiteral)
            .Select(x => (string)x.GetRawConstantValue()!)
            .Append("system:root");

        Should.NotThrow(() => PermissionCatalogVerifier.Verify(
            catalog,
            declared));
    }
}
