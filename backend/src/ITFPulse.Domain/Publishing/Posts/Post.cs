using ITFPulse.Domain.Common;
using ITFPulse.Domain.Publishing.Posts.Events;

namespace ITFPulse.Domain.Publishing.Posts;

public sealed class Post : IAggregateRoot
{
    private Post(PostId id, AuthorId authorId, PostContent content)
    {
        Id = id.Value;
        AuthorId = authorId;
        Content = content;
    }

    public Guid Id { get; }
    public PostId PostId => new(Id);
    public AuthorId AuthorId { get; }
    public PostContent Content { get; }
    public bool IsPublished { get; private set; }
    public DateTime? PublishedAt { get; private set; }
    public List<IDomainEvent> Events { get; } = [];
    public IReadOnlyCollection<IDomainEvent> DomainEvents => Events.AsReadOnly();

    public static Post Create(PostId id, AuthorId authorId, PostContent content)
        => new(id, authorId, content);

    public void Publish()
    {
        if (IsPublished)
        {
            return;
        }

        IsPublished = true;
        PublishedAt = DateTime.UtcNow;
        AddDomainEvent(new PostPublished(PostId, AuthorId));
    }

    public void ClearDomainEvents() => Events.Clear();

    private void AddDomainEvent(IDomainEvent domainEvent) => Events.Add(domainEvent);
}
