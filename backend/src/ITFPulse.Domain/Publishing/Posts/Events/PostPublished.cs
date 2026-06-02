using ITFPulse.Domain.Common;

namespace ITFPulse.Domain.Publishing.Posts.Events;

public sealed record PostPublished(
    PostId PostId,
    AuthorId AuthorId,
    DateTime OccurredAt) : IDomainEvent
{
    public PostPublished(PostId postId, AuthorId authorId)
        : this(postId, authorId, DateTime.UtcNow)
    {
    }
}
