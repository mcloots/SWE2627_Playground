using ITFPulse.Domain.Posts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFPulse.Infrastructure.Persistence.Configurations
{
    public class PostConfiguration : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            builder.ToTable("Posts");

            builder.HasKey(post => post.Id);

            builder.Property(post => post.AuthorId)
                .IsRequired();

            builder.Property(post => post.PostContent)
                .HasConversion(
                    postContent => postContent.Value,
                    value => new PostContent(value))
                .HasColumnName("Content")
                .HasMaxLength(PostContent.MaxLength)
                .IsRequired();

            builder.Property(post => post.CreatedAt)
                .IsRequired();

            builder.HasIndex(post => post.AuthorId);

            builder.Ignore(post => post.Comments);
        }
    }
}
