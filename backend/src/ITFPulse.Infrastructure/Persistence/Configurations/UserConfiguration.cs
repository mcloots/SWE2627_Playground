using ITFPulse.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFPulse.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(user => user.Id);

            builder.Property(user => user.ExternalUserId)
                .HasConversion(
                    externalUserId => externalUserId.Value,
                    value => new ExternalUserId(value))
                .HasColumnName("ExternalUserId")
                .HasMaxLength(200)
                .IsRequired();

            builder.HasIndex(user => user.ExternalUserId)
                .IsUnique();

            builder.Property(user => user.Email)
                .HasConversion(
                    email => email.Value,
                    value => new Email(value))
                .HasColumnName("Email")
                .HasMaxLength(320)
                .IsRequired();

            builder.Property(user => user.UserName)
                .HasConversion(
                    userName => userName.Value,
                    value => new UserName(value))
                .HasColumnName("UserName")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(user => user.DisplayName)
                .HasConversion(
                    displayName => displayName.Value,
                    value => new DisplayName(value))
                .HasColumnName("DisplayName")
                .HasMaxLength(150)
                .IsRequired();

            builder.Ignore(user => user.Profile);
            builder.Ignore(user => user.Posts);
            builder.Ignore(user => user.Notifications);
        }
    }
}
