using MediatR;

namespace Strata.Dispatch.MediatR;

internal sealed class ValidationBehaviour<TRequest, TResponse>(
    IServiceProvider services, IReadOnlyList<RegisteredValidator<TRequest>> registrations)
    : IPipelineBehavior<DispatchRequest<TRequest, TResponse>, DispatchResult<TResponse>>
    where TRequest : IDispatchRequest<TResponse>
{
    private static readonly ValidationError InvalidRequest = new(string.Empty, "The request is invalid.");

    public async Task<DispatchResult<TResponse>> Handle(
        DispatchRequest<TRequest, TResponse> request,
        RequestHandlerDelegate<DispatchResult<TResponse>> next,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var errors = new List<ValidationError>();

        foreach (var registration in registrations)
        {
            var validator = registration.Resolve(services);
            var result = await validator.ValidateAsync(request.Request, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();

            foreach (var failure in result.Errors)
            {
                var error = failure.ErrorCode is { } code && registration.PublicErrors.TryGetValue(code, out var publicError)
                    ? publicError
                    : InvalidRequest;
                errors.Add(error);
            }
        }

        if (errors.Count > 0)
        {
            return new DispatchResult<TResponse>.Invalid(errors.AsReadOnly());
        }

        cancellationToken.ThrowIfCancellationRequested();
        return await next(cancellationToken).ConfigureAwait(false);
    }
}
