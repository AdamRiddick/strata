using System.Reflection;
using System.Text.Json;
using Strata.Dispatch;
using Strata.Dispatch.MediatR;
using Strata.Operations.Liveness;
using Xunit;

namespace Strata.UnitTests.Architecture;

public sealed class DependencyBoundaryTests
{
    [Fact]
    public void HostDependsOnOperationsAndOperationsDoesNotDependOnHost()
    {
        var host = Assembly.Load("Strata.Api");
        var operations = typeof(LivenessEndpoint).Assembly;

        Assert.Contains(host.GetReferencedAssemblies(), reference => reference.Name == operations.GetName().Name);
        Assert.DoesNotContain(operations.GetReferencedAssemblies(), reference => reference.Name == host.GetName().Name);
    }

    [Fact]
    public void OperationsDoesNotDependOnAzure()
    {
        var operations = typeof(LivenessEndpoint).Assembly;
        Assert.DoesNotContain(ResolvedPackages(operations), IsAzureDependency);
        Assert.DoesNotContain(operations.GetReferencedAssemblies(), reference => IsAzureDependency(reference.Name));
    }

    [Theory]
    [InlineData(typeof(IDispatcher))]
    [InlineData(typeof(LivenessEndpoint))]
    public void ContractsAndFeatureModulesDoNotDependOnMediatR(Type projectType)
    {
        var assembly = projectType.Assembly;
        Assert.DoesNotContain(ResolvedPackages(assembly), IsMediatRDependency);
        Assert.DoesNotContain(assembly.GetReferencedAssemblies(), reference =>
            IsMediatRDependency(reference.Name) || reference.Name == typeof(DispatchRegistration).Assembly.GetName().Name);
    }

    [Fact]
    public void AdapterDependsOnContractsWithoutReferencingHostOrFeatures()
    {
        var adapter = typeof(DispatchRegistration).Assembly;
        var strataReferences = adapter.GetReferencedAssemblies().Select(reference => reference.Name)
            .Where(name => name?.StartsWith("Strata.", StringComparison.Ordinal) == true);

        Assert.Equal(typeof(IDispatcher).Assembly.GetName().Name, Assert.Single(strataReferences));
    }

    private static string[] ResolvedPackages(Assembly assembly)
    {
        var graphPath = Path.Combine(AppContext.BaseDirectory, $"{assembly.GetName().Name}.project.assets.json");
        using var graph = JsonDocument.Parse(File.ReadAllText(graphPath));
        return graph.RootElement.GetProperty("targets")
            .EnumerateObject()
            .SelectMany(target => target.Value.EnumerateObject())
            .Where(dependency => dependency.Value.GetProperty("type").ValueEquals("package"))
            .Select(dependency => dependency.Name.Split('/')[0])
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static bool IsAzureDependency(string? name) =>
        name?.StartsWith("Azure.", StringComparison.OrdinalIgnoreCase) == true ||
        name?.StartsWith("Microsoft.Azure.", StringComparison.OrdinalIgnoreCase) == true;

    private static bool IsMediatRDependency(string? name) =>
        string.Equals(name, "MediatR", StringComparison.OrdinalIgnoreCase) ||
        name?.StartsWith("MediatR.", StringComparison.OrdinalIgnoreCase) == true;
}
