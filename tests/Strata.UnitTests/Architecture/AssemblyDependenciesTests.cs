using System.Reflection;
using Strata.Operations.Liveness;
using Xunit;

namespace Strata.UnitTests.Architecture;

public sealed class AssemblyDependenciesTests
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
    public void OperationsUsesNoAzureAssemblies()
    {
        var references = typeof(LivenessEndpoint).Assembly.GetReferencedAssemblies();

        Assert.DoesNotContain(references, reference =>
            reference.Name?.StartsWith("Azure.", StringComparison.Ordinal) == true ||
            reference.Name?.StartsWith("Microsoft.Azure.", StringComparison.Ordinal) == true);
    }
}
