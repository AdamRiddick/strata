using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Strata.Dispatch;
using Xunit;

namespace Strata.UnitTests.Dispatch;

public sealed class DispatchHttpTests
{
    private const string ProblemType = "urn:strata:problem:request-validation";
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(10);

    [Fact]
    public async Task ValidationFailureReturnsProblemDetailsWithoutSubmittedValues()
    {
        var probe = new DispatchProbe();
        var observation = new HttpObservation();
        await using var app = CreateTestHost(probe, observation);
        var token = TestContext.Current.CancellationToken;
        await app.StartAsync(token);
        using var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };

        using var response = await client.PostAsync($"/dispatch-fixture?value={DispatchFixtures.PrivateValue}", null, token);
        var body = await response.Content.ReadAsStringAsync(token);
        using var json = JsonDocument.Parse(body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(400, json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(ProblemType, json.RootElement.GetProperty("type").GetString());
        Assert.Equal("Enter an accepted value.", json.RootElement.GetProperty("errors").GetProperty("value")[0].GetString());
        Assert.DoesNotContain(DispatchFixtures.PrivateValue, body, StringComparison.Ordinal);
        Assert.DoesNotContain(DispatchFixtures.PrivateMessage, body, StringComparison.Ordinal);
        Assert.Equal(0, probe.HandlerCalls);
    }

    [Fact]
    public async Task AbortedRequestCancelsValidationWithoutMappingToBadRequest()
    {
        var probe = new DispatchProbe { WaitInValidator = true };
        var observation = new HttpObservation();
        await using var app = CreateTestHost(probe, observation);
        var token = TestContext.Current.CancellationToken;
        await app.StartAsync(token);
        using var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };
        using var abort = CancellationTokenSource.CreateLinkedTokenSource(token);
        var request = client.PostAsync("/dispatch-fixture?value=accepted", null, abort.Token);

        try
        {
            await probe.ValidatorEntered.Task.WaitAsync(TestTimeout, token);
        }
        finally
        {
            await abort.CancelAsync();
        }

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => request.WaitAsync(TestTimeout, token));
        var observedToken = await probe.ValidatorCancelled.Task.WaitAsync(TestTimeout, token);
        var serverToken = await observation.Completed.Task.WaitAsync(TestTimeout, token);

        Assert.True(serverToken.IsCancellationRequested);
        Assert.Equal(serverToken, observedToken);
        Assert.False(observation.MappedValidationFailure);
        Assert.Equal(0, probe.HandlerCalls);
    }

    private static WebApplication CreateTestHost(DispatchProbe probe, HttpObservation observation)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
        DispatchFixtures.Register(builder.Services, probe);
        var app = builder.Build();

        app.MapPost("/dispatch-fixture", async (string value, HttpContext context, IDispatcher dispatcher) =>
        {
            try
            {
                var result = await dispatcher.SendAsync<FixtureCommand, CommandCompleted>(new(value), context.RequestAborted);
                if (result is DispatchResult<CommandCompleted>.Invalid invalid)
                {
                    observation.MappedValidationFailure = true;
                    var errors = invalid.Errors.GroupBy(error => error.Field, StringComparer.Ordinal).ToDictionary(
                        group => group.Key, group => group.Select(error => error.Message).ToArray(), StringComparer.Ordinal);
                    return Results.ValidationProblem(errors, type: ProblemType);
                }

                return Results.NoContent();
            }
            finally
            {
                observation.Completed.TrySetResult(context.RequestAborted);
            }
        });

        return app;
    }

    private sealed class HttpObservation
    {
        internal bool MappedValidationFailure { get; set; }
        internal TaskCompletionSource<CancellationToken> Completed { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
