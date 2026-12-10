using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Sellow.Modules.Users.Persistence;

namespace Sellow.Modules.Users.Features;

internal static class GetMyProfile
{
    internal const string RouteName = "Users.GetMyProfile";

    internal static void MapEndpoint(RouteGroupBuilder users)
        => users
            .MapGet("/me", Handle)
            .WithName(RouteName)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<Ok<Response>, ProblemHttpResult, ChallengeHttpResult>> Handle(
        ClaimsPrincipal principal, UsersDbContext context, CancellationToken cancellationToken)
    {
        var externalUid = principal.FindFirst("sub")?.Value;

        if (string.IsNullOrWhiteSpace(externalUid))
        {
            return TypedResults.Challenge();
        }

        var profile = await context.Users
            .AsNoTracking()
            .Where(x => x.ExternalUid == externalUid)
            .Select(x => new
            {
                x.Id,
                x.Email,
                x.Username,
                x.CreatedAt,
                x.Role
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (profile is null)
        {
            return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, title: "User not found.");
        }

        return TypedResults.Ok(new Response(
            profile.Id,
            profile.Email,
            profile.Username,
            profile.CreatedAt,
            profile.Role.ToString()
        ));
    }

    internal sealed record Response(
        Guid Id,
        string Email,
        string Username,
        DateTimeOffset CreatedAt,
        string Role);
}
