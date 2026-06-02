using ITFPulse.Domain.Publishing.Posts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFPulse.Infrastructure.Persistence.Publishing;

internal sealed class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("post_comments", table =>
        {
            table.HasCheckConstraint("ck_post_comments_text_not_empty", "length(btrim(text)) > 0");
        });

        builder.HasKey(comment => comment.Id);

        builder.Property<Guid>("PostId")
            .HasColumnName("post_id")
            .IsRequired();

        builder.Property(comment => comment.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(comment => comment.AuthorId)
            .HasColumnName("author_id")
            .HasConversion(authorId => authorId.Value, value => new AuthorId(value))
            .IsRequired();

        builder.Property(comment => comment.Text)
            .HasColumnName("text")
            .HasConversion(text => text.Value, value => new CommentText(value))
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(comment => comment.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
    }
}
