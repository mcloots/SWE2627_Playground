using ITFPulse.Domain.Posts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFPulse.Infrastructure.Persistence.Configurations
{
    public class PostLikeConfiguration : IEntityTypeConfiguration<PostLike>
    {
        public void Configure(EntityTypeBuilder<PostLike> builder)
        {
            builder.ToTable("PostLikes");
            builder.HasKey(like => like.Id);
            builder.Property(like => like.PostId).IsRequired();
            builder.Property(like => like.UserId).IsRequired();
            builder.Property(like => like.CreatedAt).IsRequired();
            builder.HasIndex(like => new { like.PostId, like.UserId }).IsUnique();
        }
    }
}
