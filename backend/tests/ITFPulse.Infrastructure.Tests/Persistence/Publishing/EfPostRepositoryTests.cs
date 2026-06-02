using ITFPulse.Domain.Publishing.Posts;
using ITFPulse.Infrastructure.Persistence.Publishing;
using ITFPulse.Infrastructure.Publishing.Posts;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace ITFPulse.Infrastructure.Tests.Persistence.Publishing;

public sealed class EfPostRepositoryTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16-alpine")
        .WithDatabase("itfpulse")
        .WithUsername("itfpulse")
        .WithPassword("itfpulse")
        .Build();

    public Task InitializeAsync() => _postgres.StartAsync();

    public Task DisposeAsync() => _postgres.DisposeAsync().AsTask();

    [Fact]
    public async Task AddAsync_persists_published_post_with_comments_and_likes()
    {
        await using var dbContext = CreateDbContext();
        await dbContext.Database.MigrateAsync();

        var post = Post.Create(PostId.New(), AuthorId.New(), new PostContent("Class reminder"));
        var commenterId = AuthorId.New();
        var likerId = AuthorId.New();

        post.Publish();
        post.AddComment(commenterId, new CommentText("Thanks for the update"));
        post.LikeBy(likerId);

        var repository = new EfPostRepository(dbContext);
        await repository.AddAsync(post);

        dbContext.ChangeTracker.Clear();

        var savedPost = await dbContext.Posts
            .Include(saved => saved.Comments)
            .Include(saved => saved.Likes)
            .SingleAsync(saved => saved.Id == post.Id);

        Assert.True(savedPost.IsPublished);
        Assert.Equal("Class reminder", savedPost.Content.Value);
        Assert.Single(savedPost.Comments);
        Assert.Equal(commenterId, savedPost.Comments.Single().AuthorId);
        Assert.Single(savedPost.Likes);
        Assert.Equal(likerId, savedPost.Likes.Single().AuthorId);
    }

    private PublishingDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<PublishingDbContext>()
            .UseNpgsql(_postgres.GetConnectionString())
            .Options;

        return new PublishingDbContext(options);
    }
}
