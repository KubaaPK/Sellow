using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Sellow.Modules.Users.Domain;
using Sellow.Modules.Users.Persistence;
using Sellow.Modules.Users.Persistence.Configurations;

namespace Sellow.Modules.Users.Features;

internal static class CreateProfile
{
    internal static void MapEndpoint(RouteGroupBuilder users)
        => users
            .MapPost("/me", Handle)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<
                CreatedAtRoute,
                NoContent,
                ValidationProblem,
                ProblemHttpResult,
                ChallengeHttpResult>
        >
        Handle(
            Request request,
            HttpContext httpContext,
            IValidator<Request> validator,
            UsersDbContext context,
            TimeProvider timeProvider,
            CancellationToken cancellationToken
        )
    {
        var externalUid = httpContext.User.FindFirst("sub")?.Value;

        if (string.IsNullOrWhiteSpace(externalUid))
        {
            return TypedResults.Challenge();
        }

        var validation = await validator.ValidateAsync(request, cancellationToken);

        if (!validation.IsValid)
        {
            return TypedResults.ValidationProblem(validation.ToDictionary());
        }

        if (await ProfileExists(context, externalUid, cancellationToken))
        {
            return TypedResults.NoContent();
        }

        var email = httpContext.User.FindFirst("email")?.Value.Trim();

        if (string.IsNullOrWhiteSpace(email) || email.Length > User.MaxEmailLength)
        {
            return TypedResults.Problem(statusCode: StatusCodes.Status403Forbidden,
                title: "An e-mail address is rerquired to create a profile.");
        }

        var user = User.Create(Guid.CreateVersion7(), externalUid, email, request.Username!, timeProvider.GetUtcNow());

        var entry = context.Users.Add(user);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
                                                  {
                                                      SqlState: PostgresErrorCodes.UniqueViolation,
                                                      ConstraintName: UserConfiguration.ExternalUidIndex
                                                      or UserConfiguration.UsernameIndex
                                                  } conflict)
        {
            entry.State = EntityState.Detached;

            if (await ProfileExists(context, externalUid, cancellationToken))
            {
                return TypedResults.NoContent();
            }

            if (conflict.ConstraintName == UserConfiguration.UsernameIndex)
            {
                return TypedResults.Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Username is already taken.");
            }

            throw;
        }

        return TypedResults.CreatedAtRoute(
            routeName: GetMyProfile.RouteName,
            routeValues: new { version = httpContext.GetRouteValue("version") });
    }

    private static Task<bool> ProfileExists(
        UsersDbContext context,
        string externalUid,
        CancellationToken cancellationToken
    ) => context.Users.AnyAsync(x => x.ExternalUid == externalUid, cancellationToken);

    internal sealed record Request(string? Username);

    internal sealed class RequestValidator : AbstractValidator<Request>
    {
        public RequestValidator()
        {
            RuleFor(x => x.Username)
                .Must(User.IsValidUsername)
                .WithMessage(
                    $"Username must contain {User.MinUsernameLength} to {User.MaxUsernameLength} ASCII letters, digits, or underscores.")
                .OverridePropertyName("username");
        }
    }
}
