using Microsoft.Extensions.DependencyInjection;

namespace PaymentService.Infrastructure;

public static class InfrastructureServiceExtensions
{
    // El servicio no persiste pagos: la decisión queda en el dominio y la respuesta es inmediata.
    public static IServiceCollection AddInfrastructure(this IServiceCollection services) => services;
}
