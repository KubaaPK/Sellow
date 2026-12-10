using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Sellow.Modules.Users.IntegrationTests.Features;

public sealed class CreateProfileTests(UsersApiFactory factory)
    : IClassFixture<UsersApiFactory>
{
    private const string ProfilePath = "/api/v1/users/me";

    [Fact]
    public async Task CreateProfile_ReturnsLocationAndPersistsProfile()
    {
        using var client = factory.CreateClientForNewAccount();
        var username = NewUsername();

        using var created = await client.PostAsJsonAsync(
            ProfilePath, new { username = username.ToUpperInvariant() });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var location = created.Headers.Location;
        Assert.NotNull(location);
        Assert.Equal(ProfilePath, new Uri(client.BaseAddress!, location).AbsolutePath);

        var profile = await client.GetFromJsonAsync<JsonElement>(location);
        Assert.NotEqual(Guid.Empty, profile.GetProperty("id").GetGuid());
        Assert.Equal(username, profile.GetProperty("username").GetString());
        Assert.Equal("User", profile.GetProperty("role").GetString());
    }

    [Fact]
    public async Task CreateProfile_RepeatedRequest_ReturnsNoContentAndKeepsSameProfile()
    {
        using var client = factory.CreateClientForNewAccount();
        var request = new { username = NewUsername() };

        using var created = await client.PostAsJsonAsync(ProfilePath, request);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var before = await client.GetFromJsonAsync<JsonElement>(ProfilePath);

        using var repeated = await client.PostAsJsonAsync(ProfilePath, request);
        Assert.Equal(HttpStatusCode.NoContent, repeated.StatusCode);

        var after = await client.GetFromJsonAsync<JsonElement>(ProfilePath);
        Assert.Equal(before.GetProperty("id").GetGuid(), after.GetProperty("id").GetGuid());
        Assert.Equal(request.username, after.GetProperty("username").GetString());
    }

    [Fact]
    public async Task CreateProfile_TwoAccountsClaimSameUsername_OneGetsConflict()
    {
        using var firstClient = factory.CreateClientForNewAccount();
        using var secondClient = factory.CreateClientForNewAccount();
        var username = NewUsername();

        var responses = await Task.WhenAll(
            firstClient.PostAsJsonAsync(ProfilePath, new { username }),
            secondClient.PostAsJsonAsync(
                ProfilePath, new { username = username.ToUpperInvariant() }));

        using var firstResponse = responses[0];
        using var secondResponse = responses[1];

        var statuses = new[] { firstResponse.StatusCode, secondResponse.StatusCode };
        Assert.Contains(HttpStatusCode.Created, statuses);
        Assert.Contains(HttpStatusCode.Conflict, statuses);

        var conflict = firstResponse.StatusCode == HttpStatusCode.Conflict
            ? firstResponse
            : secondResponse;

        Assert.Equal("application/problem+json", conflict.Content.Headers.ContentType?.MediaType);
    }

    private static string NewUsername() => $"user_{Guid.NewGuid():N}"[..24];
}
