using ITFPulse.Domain.Posts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFPulse.Infrastructure.Persistence.Configurations
{
    public class CommentLikeConfiguration : IEntityTypeConfiguration<CommentLike>
    {
        public void Configure(EntityTypeBuilder<CommentLike> builder)
        {
            builder.ToTable("CommentLikes");
            builder.HasKey(like => like.Id);
            builder.Property(like => like.CommentId).IsRequired();
            builder.Property(like => like.UserId).IsRequired();
            builder.Property(like => like.CreatedAt).IsRequired();
            builder.HasIndex(like => new { like.CommentId, like.UserId }).IsUnique();
        }
    }
}
