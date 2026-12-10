using System.Reflection;
using System.Text.Json;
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
        var graphPath = Path.Combine(AppContext.BaseDirectory, "Strata.Operations.project.assets.json");
        using var graph = JsonDocument.Parse(File.ReadAllText(graphPath));
        var packages = graph.RootElement.GetProperty("targets")
            .EnumerateObject()
            .SelectMany(target => target.Value.EnumerateObject())
            .Where(dependency => dependency.Value.GetProperty("type").ValueEquals("package"))
            .Select(dependency => dependency.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase);

        Assert.DoesNotContain(packages, IsAzureDependency);
        Assert.DoesNotContain(typeof(LivenessEndpoint).Assembly.GetReferencedAssemblies(),
            reference => IsAzureDependency(reference.Name));
    }

    private static bool IsAzureDependency(string? name) =>
        name?.StartsWith("Azure.", StringComparison.OrdinalIgnoreCase) == true ||
        name?.StartsWith("Microsoft.Azure.", StringComparison.OrdinalIgnoreCase) == true;
}
