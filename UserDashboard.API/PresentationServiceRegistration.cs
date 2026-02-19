using System.Text.Json.Serialization;
using System.Text.Json;

namespace UserDashboard.API;

public static class PresentationServiceRegistration
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(ops =>
            {
                ops.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                ops.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                ops.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        services.AddCors(ops =>
        {
            ops.AddPolicy("UserDashboardAngular", policy =>
            {
                policy.WithOrigins("http://localhost:4200")
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        return services;
    }
}
