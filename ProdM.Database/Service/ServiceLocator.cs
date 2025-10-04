using Microsoft.Extensions.DependencyInjection;

namespace ProdM.Database.Service;

public static class ServiceLocator
{
    private static IServiceProvider _serviceProvider;
    private static IServiceScopeFactory _serviceScopeFactory;

    public static void Initialize(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();
    }

    public static T GetService<T>()
    {
        // Cria um novo escopo para serviços scoped
        using var scope = _serviceScopeFactory.CreateScope();
        return scope.ServiceProvider.GetRequiredService<T>();
    }
}