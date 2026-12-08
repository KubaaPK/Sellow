namespace Sellow.Modules.Users.Domain;

internal sealed class User
{
    internal const int MaxExternalUidLength = 128;
    internal const int MaxEmailLength = 254;
    internal const int MinUsernameLength = 3;
    internal const int MaxUsernameLength = 24;

    public Guid Id { get; private set; }
    public string ExternalUid { get; private set; }
    public string Email { get; private set; }
    public string Username { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public UserRole Role { get; private set; }

    private User(
        Guid id,
        string externalUid,
        string email,
        string username,
        DateTimeOffset createdAt,
        UserRole role)
    {
        Id = id;
        ExternalUid = externalUid;
        Email = email;
        Username = username;
        CreatedAt = createdAt;
        Role = role;
    }

    internal static User Create(
        Guid id,
        string externalUid,
        string email,
        string username,
        DateTimeOffset createdAt)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("User ID must be set.", nameof(id));
        }

        if (createdAt == default)
        {
            throw new ArgumentException("Creation time must be set.", nameof(createdAt));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(externalUid);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(
            externalUid.Length, MaxExternalUidLength, nameof(externalUid));

        return new User(
            id,
            externalUid,
            Normalize(email, MaxEmailLength, nameof(email)),
            NormalizeUsername(username),
            createdAt.ToUniversalTime(),
            UserRole.User);
    }

    private static string NormalizeUsername(string username)
    {
        var trimmed = Normalize(username, MaxUsernameLength, nameof(username));

        if (trimmed.Length < MinUsernameLength ||
            trimmed.Any(character => !char.IsAsciiLetterOrDigit(character) && character != '_'))
        {
            throw new ArgumentException(
                $"Username must contain {MinUsernameLength} to {MaxUsernameLength} ASCII letters, digits, or underscores.",
                nameof(username));
        }

        return trimmed.ToLowerInvariant();
    }

    private static string Normalize(
        string value, int maxLength, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);

        var trimmed = value.Trim();
        ArgumentOutOfRangeException.ThrowIfGreaterThan(
            trimmed.Length, maxLength, parameterName);

        return trimmed;
    }
}

internal enum UserRole
{
    User,
    Admin
}
