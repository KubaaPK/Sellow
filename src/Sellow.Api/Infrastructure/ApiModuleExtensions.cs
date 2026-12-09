using Sellow.Modules.Users;

namespace Sellow.Api.Infrastructure;

internal static class ApiModuleExtensions
{
    internal static WebApplicationBuilder AddModules(this WebApplicationBuilder builder)
    {
        builder.Services.AddUsersModule(builder.Configuration);

        return builder;
    }
}
