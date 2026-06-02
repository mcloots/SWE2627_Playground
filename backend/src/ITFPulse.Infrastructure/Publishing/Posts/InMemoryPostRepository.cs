using System.Collections.Concurrent;
using ITFPulse.Application.Publishing.Posts;
using ITFPulse.Domain.Publishing.Posts;

namespace ITFPulse.Infrastructure.Publishing.Posts;

public sealed class InMemoryPostRepository : IPostRepository
{
    private readonly ConcurrentDictionary<Guid, Post> _posts = new();

    public Task AddAsync(Post post, CancellationToken cancellationToken = default)
    {
        _posts[post.Id] = post;

        return Task.CompletedTask;
    }
}
