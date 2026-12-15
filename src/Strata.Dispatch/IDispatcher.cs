namespace Strata.Dispatch;

public interface IDispatcher
{
    Task<DispatchResult<TResponse>> SendAsync<TRequest, TResponse>(
        TRequest request, CancellationToken cancellationToken)
        where TRequest : IDispatchRequest<TResponse>;
}
