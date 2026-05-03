using ITFPulse.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFPulse.Infrastructure.Persistence.Configurations
{
    public class FollowConfiguration : IEntityTypeConfiguration<Follow>
    {
        public void Configure(EntityTypeBuilder<Follow> builder)
        {
            builder.ToTable("Follows");

            builder.HasKey(follow => follow.Id);

            builder.Property(follow => follow.FollowerId)
                .IsRequired();

            builder.Property(follow => follow.FollowedId)
                .IsRequired();

            builder.Property(follow => follow.CreatedAt)
                .IsRequired();

            builder.HasIndex(follow => new { follow.FollowerId, follow.FollowedId })
                .IsUnique();
        }
    }
}
