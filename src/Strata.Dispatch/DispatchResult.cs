namespace Strata.Dispatch;

public abstract record DispatchResult<TResponse>
{
    private DispatchResult() { }

    public sealed record Success(TResponse Value) : DispatchResult<TResponse>;

    public sealed record Invalid(IReadOnlyList<ValidationError> Errors) : DispatchResult<TResponse>;
}

public sealed record ValidationError(string Field, string Message);
