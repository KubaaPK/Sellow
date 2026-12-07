using Sellow.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.AddApiInfrastructure();

var app = builder.Build();
app.UseApiInfrastructure();
app.MapApiEndpoints();

app.Run();
