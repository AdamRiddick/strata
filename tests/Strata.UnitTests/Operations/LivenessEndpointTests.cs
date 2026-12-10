using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Strata.Operations.Liveness;
using Xunit;

namespace Strata.UnitTests.Operations;

public sealed class LivenessEndpointTests
{
    [Fact]
    public async Task LivenessStaysHealthyWhenADependencyIsUnhealthy()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddHealthChecks().AddCheck("dependency", () => HealthCheckResult.Unhealthy());
        await using var app = builder.Build();
        app.MapLiveness();

        var endpoints = ((IEndpointRouteBuilder)app).DataSources.SelectMany(source => source.Endpoints);
        var endpoint = Assert.Single(endpoints.OfType<RouteEndpoint>(), route => route.RoutePattern.RawText == "/health/live");
        Assert.NotNull(endpoint.Metadata.GetMetadata<IAllowAnonymous>());

        using var body = new MemoryStream();
        var request = new DefaultHttpContext { RequestServices = app.Services };
        request.Response.Body = body;
        Assert.NotNull(endpoint.RequestDelegate);
        await endpoint.RequestDelegate(request);

        Assert.Equal(StatusCodes.Status200OK, request.Response.StatusCode);
        Assert.Equal("Healthy", Encoding.UTF8.GetString(body.ToArray()));
    }
}
