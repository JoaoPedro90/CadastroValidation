using CadastroValidation.Application.Clientes;
using CadastroValidation.Application.Clientes.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CadastroValidation.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddValidatorsFromAssemblyContaining<CriarClienteRequestValidator>(includeInternalTypes: true);
        services.AddScoped<IClienteService, ClienteService>();
        return services;
    }
}
