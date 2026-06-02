using ITFPulse.Domain.Publishing.Posts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFPulse.Infrastructure.Persistence.Publishing;

internal sealed class LikeConfiguration : IEntityTypeConfiguration<Like>
{
    public void Configure(EntityTypeBuilder<Like> builder)
    {
        builder.ToTable("post_likes");

        builder.Property<Guid>("PostId")
            .HasColumnName("post_id")
            .IsRequired();

        builder.Property(like => like.AuthorId)
            .HasColumnName("author_id")
            .HasConversion(authorId => authorId.Value, value => new AuthorId(value))
            .IsRequired();

        builder.Property(like => like.LikedAt)
            .HasColumnName("liked_at")
            .IsRequired();

        builder.HasKey("PostId", nameof(Like.AuthorId));

        builder.HasIndex("PostId", nameof(Like.AuthorId))
            .IsUnique();
    }
}
