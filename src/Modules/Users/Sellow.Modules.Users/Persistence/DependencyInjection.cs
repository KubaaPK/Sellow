using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Sellow.Modules.Users.Persistence;

internal static class DependencyInjection
{
    internal static IServiceCollection AddPersistence(this IServiceCollection services, string? connectionString)
    {
        services.AddDbContext<UsersDbContext>(options =>
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "The ConnectionString:Sellow setting is required to use the Users database.");
            }

            options.UseNpgsql(connectionString,
                postgres => postgres.MigrationsHistoryTable("__ef_migrations_history", UsersDbContext.Schema));
        });

        return services;
    }
}
