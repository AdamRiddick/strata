using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Strata.Dispatch.MediatR;

public static class DispatchRegistration
{
    public static IServiceCollection AddStrataDispatch(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(DispatchRegistration).Assembly));
        services.TryAddScoped<IDispatcher, MediatRDispatcher>();
        return services;
    }

    public static IServiceCollection AddDispatchRequest<TRequest, TResponse, THandler>(
        this IServiceCollection services, Action<RequestValidatorRegistration<TRequest>> configureValidators)
        where TRequest : IDispatchRequest<TResponse>
        where THandler : class, IDispatchHandler<TRequest, TResponse>
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configureValidators);

        if (services.Any(descriptor => descriptor.ServiceType == typeof(IDispatchHandler<TRequest, TResponse>)))
        {
            throw new InvalidOperationException($"Dispatch is already registered for {typeof(TRequest).Name}.");
        }

        var registration = new RequestValidatorRegistration<TRequest>();
        configureValidators(registration);
        var validators = registration.Register(services);

        services.AddScoped<IDispatchHandler<TRequest, TResponse>, THandler>();
        services.AddScoped<IRequestHandler<DispatchRequest<TRequest, TResponse>, DispatchResult<TResponse>>,
            DispatchRequestHandler<TRequest, TResponse>>();
        services.AddScoped<IPipelineBehavior<DispatchRequest<TRequest, TResponse>, DispatchResult<TResponse>>>(
            provider => new ValidationBehaviour<TRequest, TResponse>(provider, validators));
        return services;
    }
}
