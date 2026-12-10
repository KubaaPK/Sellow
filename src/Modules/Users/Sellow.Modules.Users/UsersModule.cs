using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Sellow.Modules.Users.Features;
using Sellow.Modules.Users.Persistence;

namespace Sellow.Modules.Users;

internal static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services)
    {
        services
            .AddPersistence()
            .AddScoped<IValidator<CreateProfile.Request>, CreateProfile.RequestValidator>()
            .TryAddSingleton(TimeProvider.System);

        return services;
    }

    public static void MapUsersModule(this IEndpointRouteBuilder routes)
    {
        var users = routes
            .MapGroup("/users")
            .WithTags("Users")
            .RequireAuthorization();

        GetMyProfile.MapEndpoint(users);
        CreateProfile.MapEndpoint(users);
    }
}
