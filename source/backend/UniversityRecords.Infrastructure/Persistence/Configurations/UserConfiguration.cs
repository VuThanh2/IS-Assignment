using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityRecords.Domain;

namespace UniversityRecords.Infrastructure;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public const int PasswordHashMaxLength = 256;
    public const int RoleMaxLength = 32;

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever();

        builder.Property(u => u.Username)
            .HasConversion(username => username.Value, value => Username.Create(value).Value)
            .HasMaxLength(Username.MaxLength);
        builder.HasIndex(u => u.Username).IsUnique();

        builder.Property(u => u.PasswordHash).HasMaxLength(PasswordHashMaxLength);

        builder.OwnsMany(u => u.Roles, roles =>
        {
            roles.ToTable("user_roles");
            roles.WithOwner().HasForeignKey(r => r.UserId);
            roles.HasKey(r => new { r.UserId, r.Role });
            roles.Property(r => r.Role).HasConversion<string>().HasMaxLength(RoleMaxLength);
        });
        builder.Navigation(u => u.Roles).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
