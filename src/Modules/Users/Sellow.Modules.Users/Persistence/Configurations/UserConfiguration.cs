using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sellow.Modules.Users.Domain;

namespace Sellow.Modules.Users.Persistence.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    internal const string ExternalUidIndex = "ux_users_external_uid";
    internal const string UsernameIndex = "ux_users_username";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(x => x.Id);
        builder
            .Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder
            .Property(x => x.ExternalUid)
            .HasColumnName("external_uid")
            .HasMaxLength(User.MaxExternalUidLength)
            .IsRequired();

        builder
            .Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(User.MaxEmailLength)
            .IsRequired();

        builder
            .Property(x => x.Username)
            .HasColumnName("username")
            .HasMaxLength(User.MaxUsernameLength)
            .IsRequired();

        builder
            .Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone");

        builder
            .Property(x => x.Role)
            .HasColumnName("role")
            .HasConversion<string>()
            .HasMaxLength(16);

        builder
            .HasIndex(x => x.ExternalUid)
            .IsUnique()
            .HasDatabaseName(ExternalUidIndex);

        builder
            .HasIndex(x => x.Username)
            .IsUnique()
            .HasDatabaseName(UsernameIndex);
    }
}
