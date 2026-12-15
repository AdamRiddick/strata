using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Strata.Dispatch;
using Strata.Dispatch.MediatR;
using Xunit;

namespace Strata.UnitTests.Dispatch;

public sealed class DispatchTests
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(10);

    [Fact]
    public async Task DispatchReturnsCommandCompletionAndQueryValue()
    {
        var probe = new DispatchProbe();
        using var provider = CreateProvider(probe);
        using var scope = provider.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();
        var token = TestContext.Current.CancellationToken;

        var command = await dispatcher.SendAsync<FixtureCommand, CommandCompleted>(new("accepted"), token);
        var query = await dispatcher.SendAsync<FixtureQuery, string>(new("accepted"), token);

        Assert.IsType<DispatchResult<CommandCompleted>.Success>(command);
        Assert.Equal("accepted", Assert.IsType<DispatchResult<string>.Success>(query).Value);
        Assert.Equal(2, probe.HandlerCalls);
    }

    [Fact]
    public async Task InvalidCommandAndQueryReturnSafeErrorsWithoutInvokingHandlers()
    {
        var probe = new DispatchProbe();
        using var provider = CreateProvider(probe);
        using var scope = provider.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();
        var token = TestContext.Current.CancellationToken;

        var command = await dispatcher.SendAsync<FixtureCommand, CommandCompleted>(new(DispatchFixtures.PrivateValue), token);
        var query = await dispatcher.SendAsync<FixtureQuery, string>(new(DispatchFixtures.PrivateValue), token);

        Assert.Equal(new ValidationError("value", "Enter an accepted value."),
            Assert.Single(Assert.IsType<DispatchResult<CommandCompleted>.Invalid>(command).Errors));
        Assert.Equal(new ValidationError(string.Empty, "The request is invalid."),
            Assert.Single(Assert.IsType<DispatchResult<string>.Invalid>(query).Errors));
        Assert.Equal(0, probe.HandlerCalls);
    }

    [Fact]
    public async Task RequestWithExplicitlyNoValidatorsCanRun()
    {
        var probe = new DispatchProbe();
        using var provider = CreateProvider(probe);
        using var scope = provider.CreateScope();

        var result = await scope.ServiceProvider.GetRequiredService<IDispatcher>()
            .SendAsync<UncheckedQuery, string>(new("accepted"), TestContext.Current.CancellationToken);

        Assert.Equal("accepted", Assert.IsType<DispatchResult<string>.Success>(result).Value);
        Assert.False(probe.ValidatorEntered.Task.IsCompleted);
    }

    [Fact]
    public void OmittingTheValidationDeclarationIsAConfigurationError()
    {
        var services = new ServiceCollection();

        Assert.Throws<InvalidOperationException>(() =>
            services.AddDispatchRequest<UncheckedQuery, string, UncheckedQueryHandler>(_ => { }));
    }

    [Fact]
    public async Task MissingDeclaredValidatorStopsDispatchBeforeTheHandler()
    {
        var probe = new DispatchProbe();
        var services = new ServiceCollection();
        DispatchFixtures.Register(services, probe);
        services.RemoveAll<FixtureCommandValidator>();
        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();

        await Assert.ThrowsAsync<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<IDispatcher>()
            .SendAsync<FixtureCommand, CommandCompleted>(new("accepted"), TestContext.Current.CancellationToken));

        Assert.Equal(0, probe.HandlerCalls);
    }

    [Fact]
    public async Task PreCancelledDispatchDoesNotStartValidationOrHandling()
    {
        var probe = new DispatchProbe();
        using var provider = CreateProvider(probe);
        using var scope = provider.CreateScope();
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => scope.ServiceProvider.GetRequiredService<IDispatcher>()
            .SendAsync<FixtureQuery, string>(new("accepted"), cancellation.Token));

        Assert.Equal(cancellation.Token, exception.CancellationToken);
        Assert.False(probe.ValidatorEntered.Task.IsCompleted);
        Assert.Equal(0, probe.HandlerCalls);
    }

    [Fact]
    public async Task CancellationDuringValidationSkipsTheHandler()
    {
        var probe = new DispatchProbe { WaitInValidator = true };
        using var provider = CreateProvider(probe);
        using var scope = provider.CreateScope();
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var dispatch = scope.ServiceProvider.GetRequiredService<IDispatcher>()
            .SendAsync<FixtureQuery, string>(new("accepted"), cancellation.Token);

        try
        {
            Assert.Equal(cancellation.Token, await probe.ValidatorEntered.Task.WaitAsync(TestTimeout, TestContext.Current.CancellationToken));
        }
        finally
        {
            await cancellation.CancelAsync();
        }

        var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => dispatch.WaitAsync(TestTimeout, TestContext.Current.CancellationToken));
        Assert.Equal(cancellation.Token, exception.CancellationToken);
        Assert.Equal(0, probe.HandlerCalls);
    }

    [Fact]
    public async Task RunningHandlerObservesTheOriginalCancellationToken()
    {
        var probe = new DispatchProbe { WaitInHandler = true };
        using var provider = CreateProvider(probe);
        using var scope = provider.CreateScope();
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var dispatch = scope.ServiceProvider.GetRequiredService<IDispatcher>()
            .SendAsync<FixtureCommand, CommandCompleted>(new("accepted"), cancellation.Token);

        try
        {
            Assert.Equal(cancellation.Token, await probe.HandlerEntered.Task.WaitAsync(TestTimeout, TestContext.Current.CancellationToken));
        }
        finally
        {
            await cancellation.CancelAsync();
        }

        var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => dispatch.WaitAsync(TestTimeout, TestContext.Current.CancellationToken));
        Assert.Equal(cancellation.Token, exception.CancellationToken);
        Assert.Equal(1, probe.HandlerCalls);
    }

    private static ServiceProvider CreateProvider(DispatchProbe probe)
    {
        var services = new ServiceCollection();
        DispatchFixtures.Register(services, probe);
        return services.BuildServiceProvider(validateScopes: true);
    }
}
