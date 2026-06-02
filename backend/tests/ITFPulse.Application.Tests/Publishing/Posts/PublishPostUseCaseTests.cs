using ITFPulse.Application.Publishing.Posts;
using ITFPulse.Application.Publishing.Posts.PublishPost;
using ITFPulse.Domain.Publishing.Posts;
using ITFPulse.Domain.Publishing.Posts.Events;

namespace ITFPulse.Application.Tests.Publishing.Posts;

public sealed class PublishPostUseCaseTests
{
    [Fact]
    public async Task Execute_creates_publishes_and_saves_post()
    {
        var repository = new SpyPostRepository();
        var useCase = new PublishPostUseCase(repository);

        var result = await useCase.ExecuteAsync(
            new PublishPostCommand(Guid.NewGuid(), "Class reminder"));

        Assert.NotEqual(Guid.Empty, result.PostId);
        Assert.NotNull(repository.SavedPost);
        Assert.True(repository.SavedPost.IsPublished);
        Assert.Contains(repository.SavedPost.DomainEvents, domainEvent => domainEvent is PostPublished);
    }

    private sealed class SpyPostRepository : IPostRepository
    {
        public Post? SavedPost { get; private set; }

        public Task AddAsync(Post post, CancellationToken cancellationToken = default)
        {
            SavedPost = post;

            return Task.CompletedTask;
        }
    }
}
