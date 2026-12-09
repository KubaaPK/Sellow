using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sellow.Modules.Users.Persistence;

namespace Sellow.Modules.Users;

internal static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services, IConfiguration configuration)
        => services.AddPersistence(configuration.GetConnectionString("Sellow"));
}
