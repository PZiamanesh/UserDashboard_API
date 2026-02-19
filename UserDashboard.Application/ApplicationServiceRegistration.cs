using Microsoft.Extensions.DependencyInjection;
using UserDashboard.Application.Interfaces;
using UserDashboard.Application.Services;

namespace UserDashboard.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}
