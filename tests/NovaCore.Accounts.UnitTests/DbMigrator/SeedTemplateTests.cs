using System.Text.Json;

using NovaCore.BuildingBlock.Migration;
using NovaCore.Accounts.DbMigrator.Seeders.Accounts.Processors.SeedRootAccount;

namespace NovaCore.Accounts.UnitTests.DbMigrator;

public sealed class SeedTemplateTests
{
    public static TheoryData<string> Templates()
    {
        var data = new TheoryData<string>();
        data.Add(
            Path.Combine(
                SeedFiles.DirectoryOf(typeof(SeedRootAccountProcessor)),
                "Seeds"));
        return data;
    }

    [Theory]
    [MemberData(nameof(Templates))]
    public void PlainSeedFile_HasOnlyEmptyValues(string folder)
    {
        var files = Directory.GetFiles(folder, "*.seed.json")
            .Where(x => !x.EndsWith(
                ".secret.seed.json",
                StringComparison.Ordinal));

        foreach (var path in files)
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            HasOnlyEmptyValues(document.RootElement).ShouldBeTrue(path);
        }
    }

    private static bool HasOnlyEmptyValues(
        JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.Object => element
            .EnumerateObject()
            .All(x => HasOnlyEmptyValues(x.Value)),
        JsonValueKind.Array => element.EnumerateArray().All(HasOnlyEmptyValues),
        JsonValueKind.String => element.GetString() is "",
        _ => false,
    };
}
