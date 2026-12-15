namespace Strata.Dispatch;

public interface IDispatchHandler<in TRequest, TResponse>
    where TRequest : IDispatchRequest<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
}
