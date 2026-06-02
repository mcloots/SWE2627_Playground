using ITFPulse.Domain.Publishing.Posts;
using Microsoft.EntityFrameworkCore;

namespace ITFPulse.Infrastructure.Persistence.Publishing;

public sealed class PublishingDbContext : DbContext
{
    public PublishingDbContext(DbContextOptions<PublishingDbContext> options)
        : base(options)
    {
    }

    public DbSet<Post> Posts => Set<Post>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("publishing");
        modelBuilder.ApplyConfiguration(new PostConfiguration());
        modelBuilder.ApplyConfiguration(new CommentConfiguration());
        modelBuilder.ApplyConfiguration(new LikeConfiguration());
    }
}
