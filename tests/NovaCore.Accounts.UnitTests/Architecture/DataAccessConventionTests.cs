using System.Reflection;

using NovaCore.Accounts.Application;
using NovaCore.Accounts.Persistence.Engine;

namespace NovaCore.Accounts.UnitTests.Architecture;

/// <summary>
/// Keeps handlers, services and repositories in their own layers
/// </summary>
public sealed class DataAccessConventionTests
{
    private static readonly Assembly _application = typeof(DependencyInjection).Assembly;
    private static readonly Assembly _persistence = typeof(AccountsDbContext).Assembly;

    [Fact]
    public void Application_ReferencesNoDataLibrary()
    {
        var broken = _application
            .GetReferencedAssemblies()
            .Select(x => x.Name!)
            .Where(x => x.StartsWith("Microsoft.EntityFrameworkCore")
                || x.StartsWith("MongoDB")
                || x.StartsWith("Npgsql"))
            .ToArray();

        broken.ShouldBeEmpty();
    }

    [Fact]
    public void EveryDataAccessPort_HasAnImplementation()
    {
        var implemented = _application
            .GetTypes()
            .Concat(_persistence.GetTypes())
            .Where(x => x is { IsClass: true, IsAbstract: false })
            .SelectMany(x => x.GetInterfaces())
            .ToHashSet();

        var broken = _application
            .GetTypes()
            .Where(x => x.IsInterface && IsDataAccessPort(x))
            .Where(x => !implemented.Contains(x))
            .Select(x => x.FullName)
            .ToArray();

        broken.ShouldBeEmpty();
    }

    [Fact]
    public void Repositories_ExposeNoQueryOrInclude()
    {
        var broken = _application
            .GetTypes()
            .Where(x => x.IsInterface && x.Name.EndsWith("Repository"))
            .SelectMany(x => x.GetMethods())
            .Where(x => x.GetParameters()
                .Select(p => p.ParameterType)
                .Append(x.ReturnType)
                .Any(t => t.ToString().Contains("System.Linq.IQueryable")))
            .Select(x => $"{x.DeclaringType!.Name}.{x.Name}")
            .ToArray();

        broken.ShouldBeEmpty();
    }

    [Fact]
    public void Handlers_TakeNoRepository()
    {
        var broken = _application
            .GetTypes()
            .Where(x => x.Name.EndsWith("Handler"))
            .Where(x => x
                .GetConstructors()
                .SelectMany(c => c.GetParameters())
                .Any(p => p.ParameterType.Name.EndsWith("Repository")))
            .Select(x => x.Name)
            .ToArray();

        broken.ShouldBeEmpty();
    }

    private static bool IsDataAccessPort(Type type)
        => type.Name.EndsWith("Repository")
            || type.Name.EndsWith("ReadService")
            || type.Name.EndsWith("WriteService");
}
