using Arena.Integration.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Arena.Registration.Configurators;

/// <summary>
/// Configures Arena services for Entity Framework Core.
/// </summary>
public static class EfConfigurator
{
    /// <summary>
    /// Registers Arena EF Core interceptors.
    /// </summary>
    public static void AddArena(this DbContextOptionsBuilder options, IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateAsyncScope();
        var interceptor = scope.ServiceProvider.GetRequiredService<IntegrationEventPublishingInterceptor>();
        options.AddInterceptors(interceptor);
    }
}