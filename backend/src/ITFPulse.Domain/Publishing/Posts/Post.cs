using ITFPulse.Domain.Common;
using ITFPulse.Domain.Publishing.Posts.Events;

namespace ITFPulse.Domain.Publishing.Posts;

public sealed class Post : IAggregateRoot
{
    private readonly List<Comment> _comments = [];
    private readonly List<Like> _likes = [];

    private Post()
    {
        Content = null!;
    }

    private Post(PostId id, AuthorId authorId, PostContent content)
    {
        Id = id.Value;
        AuthorId = authorId;
        Content = content;
    }

    public Guid Id { get; }
    public PostId PostId => new(Id);
    public AuthorId AuthorId { get; private set; }
    public PostContent Content { get; private set; }
    public bool IsPublished { get; private set; }
    public DateTime? PublishedAt { get; private set; }
    public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();
    public IReadOnlyCollection<Like> Likes => _likes.AsReadOnly();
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

    public Comment AddComment(AuthorId authorId, CommentText text)
    {
        var comment = new Comment(Guid.NewGuid(), authorId, text, DateTime.UtcNow);
        _comments.Add(comment);

        return comment;
    }

    public Like LikeBy(AuthorId authorId)
    {
        if (_likes.Any(like => like.AuthorId == authorId))
        {
            throw new InvalidOperationException("A person can like a post only once.");
        }

        var like = new Like(authorId, DateTime.UtcNow);
        _likes.Add(like);

        return like;
    }

    public void ClearDomainEvents() => Events.Clear();

    private void AddDomainEvent(IDomainEvent domainEvent) => Events.Add(domainEvent);
}
