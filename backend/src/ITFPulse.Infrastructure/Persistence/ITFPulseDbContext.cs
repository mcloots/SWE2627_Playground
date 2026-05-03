using ITFPulse.Domain.Posts;
using ITFPulse.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace ITFPulse.Infrastructure.Persistence
{
    public class ITFPulseDbContext : DbContext
    {
        public ITFPulseDbContext(DbContextOptions<ITFPulseDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<PostLike> PostLikes => Set<PostLike>();
        public DbSet<CommentLike> CommentLikes => Set<CommentLike>();
        public DbSet<Follow> Follows => Set<Follow>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ITFPulseDbContext).Assembly);
        }
    }
}
