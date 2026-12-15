namespace Strata.Dispatch;

public interface IDispatchRequest<TResponse>;

public interface ICommand<TResponse> : IDispatchRequest<TResponse>;

public interface IQuery<TResponse> : IDispatchRequest<TResponse>;

public readonly record struct CommandCompleted;
