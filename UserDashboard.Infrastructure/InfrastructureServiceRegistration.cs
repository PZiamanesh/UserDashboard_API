using Microsoft.Extensions.DependencyInjection;
using UserDashboard.Application.Interfaces;
using UserDashboard.Infrastructure.Repositories;

namespace UserDashboard.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}