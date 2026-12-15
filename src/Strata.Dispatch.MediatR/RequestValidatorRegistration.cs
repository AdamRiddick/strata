using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Strata.Dispatch.MediatR;

public sealed class RequestValidatorRegistration<TRequest>
{
    private readonly List<RegisteredValidator<TRequest>> _validators = [];
    private bool _withoutValidators;

    internal RequestValidatorRegistration() { }

    public void Require<TValidator>(IReadOnlyDictionary<string, ValidationError> publicErrors)
        where TValidator : class, IValidator<TRequest>
    {
        ArgumentNullException.ThrowIfNull(publicErrors);

        if (_withoutValidators || _validators.Exists(validator => validator.Type == typeof(TValidator)))
        {
            throw new InvalidOperationException("A request must declare distinct validators or explicitly declare none.");
        }

        _validators.Add(new RegisteredValidator<TRequest>(
            typeof(TValidator), services => services.GetRequiredService<TValidator>(),
            new Dictionary<string, ValidationError>(publicErrors, StringComparer.Ordinal)));
    }

    public void None()
    {
        if (_validators.Count != 0)
        {
            throw new InvalidOperationException("A request with required validators cannot declare no validation.");
        }

        _withoutValidators = true;
    }

    internal IReadOnlyList<RegisteredValidator<TRequest>> Register(IServiceCollection services)
    {
        if (!_withoutValidators && _validators.Count == 0)
        {
            throw new InvalidOperationException("Declare the request's required validators or explicitly declare none.");
        }

        foreach (var validator in _validators)
        {
            services.TryAddScoped(validator.Type);
        }

        return _validators.ToArray();
    }
}

internal sealed record RegisteredValidator<TRequest>(
    Type Type,
    Func<IServiceProvider, IValidator<TRequest>> Resolve,
    IReadOnlyDictionary<string, ValidationError> PublicErrors);
