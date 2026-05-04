using ITFPulse.Domain.Posts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFPulse.Infrastructure.Persistence.Configurations
{
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.ToTable("Comments");
            builder.HasKey(comment => comment.Id);

            builder.Property(comment => comment.PostId).IsRequired();
            builder.Property(comment => comment.AuthorId).IsRequired();
            builder.Property(comment => comment.CreatedAt).IsRequired();

            builder.Property(comment => comment.CommentContent)
                .HasConversion(content => content.Value, value => new CommentContent(value))
                .HasColumnName("Content")
                .HasMaxLength(CommentContent.MaxLength)
                .IsRequired();

            builder.HasIndex(comment => comment.PostId);
        }
    }
}
