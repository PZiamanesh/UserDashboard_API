using UserDashboard.API;
using UserDashboard.Application;
using UserDashboard.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPresentation();
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

var app = builder.Build();

app.UseCors("UserDashboardAngular");
app.MapControllers();

app.Run();
