using MediatR;

namespace Strata.Dispatch.MediatR;

internal sealed class MediatRDispatcher(ISender sender) : IDispatcher
{
    public Task<DispatchResult<TResponse>> SendAsync<TRequest, TResponse>(
        TRequest request, CancellationToken cancellationToken)
        where TRequest : IDispatchRequest<TResponse>
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        return sender.Send(new DispatchRequest<TRequest, TResponse>(request), cancellationToken);
    }
}

internal sealed record DispatchRequest<TRequest, TResponse>(TRequest Request)
    : IRequest<DispatchResult<TResponse>>
    where TRequest : IDispatchRequest<TResponse>;

internal sealed class DispatchRequestHandler<TRequest, TResponse>(IDispatchHandler<TRequest, TResponse> handler)
    : IRequestHandler<DispatchRequest<TRequest, TResponse>, DispatchResult<TResponse>>
    where TRequest : IDispatchRequest<TResponse>
{
    public async Task<DispatchResult<TResponse>> Handle(
        DispatchRequest<TRequest, TResponse> request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var value = await handler.HandleAsync(request.Request, cancellationToken).ConfigureAwait(false);
        return new DispatchResult<TResponse>.Success(value);
    }
}
