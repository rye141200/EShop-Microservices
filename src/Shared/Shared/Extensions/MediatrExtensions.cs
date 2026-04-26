using System;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Shared.Behaviors;

namespace Shared.Extensions;

public static class MediatrExtensions
{
    public static IServiceCollection RegisterMediatrFromAssembly(
        this IServiceCollection service,
        Assembly assembly
    )
    {
        service.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(assembly);
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
            config.AddOpenBehavior(typeof(LoggingBehavior<,>));
        });
        return service;
    }
}
