using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Sellow.Modules.Users.Domain;

namespace Sellow.Modules.Users.Persistence;

internal sealed class UsersDbContext(DbContextOptions<UsersDbContext> options) : DbContext(options)
{
    internal const string Schema = "users";

    internal DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        modelBuilder.HasDefaultSchema(Schema);
    }
}
