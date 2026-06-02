using ITFPulse.Domain.Publishing.Posts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFPulse.Infrastructure.Persistence.Publishing;

internal sealed class PostConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.ToTable("posts", table =>
        {
            table.HasCheckConstraint("ck_posts_content_not_empty", "length(btrim(content)) > 0");
        });

        builder.HasKey(post => post.Id);

        builder.Property(post => post.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(post => post.AuthorId)
            .HasColumnName("author_id")
            .HasConversion(authorId => authorId.Value, value => new AuthorId(value))
            .IsRequired();

        builder.Property(post => post.Content)
            .HasColumnName("content")
            .HasConversion(content => content.Value, value => new PostContent(value))
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(post => post.IsPublished)
            .HasColumnName("is_published")
            .IsRequired();

        builder.Property(post => post.PublishedAt)
            .HasColumnName("published_at");

        builder.Ignore(post => post.PostId);
        builder.Ignore(post => post.Events);
        builder.Ignore(post => post.DomainEvents);

        builder.HasMany(post => post.Comments)
            .WithOne()
            .HasForeignKey("PostId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(post => post.Comments)
            .HasField("_comments")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(post => post.Likes)
            .WithOne()
            .HasForeignKey("PostId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(post => post.Likes)
            .HasField("_likes")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
