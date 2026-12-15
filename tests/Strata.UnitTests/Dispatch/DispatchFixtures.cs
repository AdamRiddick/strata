using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Strata.Dispatch;
using Strata.Dispatch.MediatR;

namespace Strata.UnitTests.Dispatch;

internal static class DispatchFixtures
{
    internal const string PrivateValue = "private-submitted-value";
    internal const string PrivateMessage = "internal validation detail";

    internal static void Register(IServiceCollection services, DispatchProbe probe)
    {
        services.AddSingleton(probe);
        services.AddStrataDispatch();
        services.AddDispatchRequest<FixtureCommand, CommandCompleted, FixtureCommandHandler>(validators =>
            validators.Require<FixtureCommandValidator>(new Dictionary<string, ValidationError>(StringComparer.Ordinal)
            {
                ["invalid-value"] = new("value", "Enter an accepted value."),
            }));
        services.AddDispatchRequest<FixtureQuery, string, FixtureQueryHandler>(validators =>
            validators.Require<FixtureQueryValidator>(new Dictionary<string, ValidationError>(StringComparer.Ordinal)));
        services.AddDispatchRequest<UncheckedQuery, string, UncheckedQueryHandler>(validators => validators.None());
    }

    internal static async Task<bool> ValidateAsync(string value, DispatchProbe probe, CancellationToken cancellationToken)
    {
        probe.ValidatorEntered.TrySetResult(cancellationToken);
        if (probe.WaitInValidator)
        {
            try
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                probe.ValidatorCancelled.TrySetResult(cancellationToken);
                throw;
            }
        }

        return value != PrivateValue;
    }
}

internal sealed class DispatchProbe
{
    private int _handlerCalls;

    internal bool WaitInValidator { get; init; }
    internal bool WaitInHandler { get; init; }
    internal int HandlerCalls => Volatile.Read(ref _handlerCalls);
    internal TaskCompletionSource<CancellationToken> ValidatorEntered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    internal TaskCompletionSource<CancellationToken> ValidatorCancelled { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    internal TaskCompletionSource<CancellationToken> HandlerEntered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    internal Task RecordHandlerAsync(CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _handlerCalls);
        HandlerEntered.TrySetResult(cancellationToken);
        return WaitInHandler ? Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken) : Task.CompletedTask;
    }
}

internal sealed record FixtureCommand(string Value) : ICommand<CommandCompleted>;
internal sealed record FixtureQuery(string Value) : IQuery<string>;
internal sealed record UncheckedQuery(string Value) : IQuery<string>;

internal sealed class FixtureCommandValidator : AbstractValidator<FixtureCommand>
{
    public FixtureCommandValidator(DispatchProbe probe)
    {
        RuleFor(request => request.Value)
            .MustAsync((value, token) => DispatchFixtures.ValidateAsync(value, probe, token))
            .WithErrorCode("invalid-value")
            .WithMessage(DispatchFixtures.PrivateMessage + " {PropertyValue}");
    }
}

internal sealed class FixtureQueryValidator : AbstractValidator<FixtureQuery>
{
    public FixtureQueryValidator(DispatchProbe probe)
    {
        RuleFor(request => request.Value)
            .CustomAsync(async (value, context, token) =>
            {
                if (!await DispatchFixtures.ValidateAsync(value, probe, token))
                {
                    context.AddFailure($"{DispatchFixtures.PrivateMessage}: {value}");
                }
            });
    }
}

internal sealed class FixtureCommandHandler(DispatchProbe probe) : IDispatchHandler<FixtureCommand, CommandCompleted>
{
    public async Task<CommandCompleted> HandleAsync(FixtureCommand request, CancellationToken cancellationToken)
    {
        await probe.RecordHandlerAsync(cancellationToken);
        return default;
    }
}

internal sealed class FixtureQueryHandler(DispatchProbe probe) : IDispatchHandler<FixtureQuery, string>
{
    public async Task<string> HandleAsync(FixtureQuery request, CancellationToken cancellationToken)
    {
        await probe.RecordHandlerAsync(cancellationToken);
        return request.Value;
    }
}

internal sealed class UncheckedQueryHandler : IDispatchHandler<UncheckedQuery, string>
{
    public Task<string> HandleAsync(UncheckedQuery request, CancellationToken cancellationToken) => Task.FromResult(request.Value);
}
