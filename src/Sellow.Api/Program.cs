using Sellow.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder
    .AddApiInfrastructure()
    .AddModules();

var app = builder.Build();
app.UseApiInfrastructure();
app.MapApiEndpoints();

app.Run();
