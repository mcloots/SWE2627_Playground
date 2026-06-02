namespace ITFPulse.Domain.Publishing.Posts;

public sealed class Comment
{
    private Comment()
    {
        Text = null!;
    }

    internal Comment(Guid id, AuthorId authorId, CommentText text, DateTime createdAt)
    {
        Id = id;
        AuthorId = authorId;
        Text = text;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public AuthorId AuthorId { get; private set; }
    public CommentText Text { get; private set; }
    public DateTime CreatedAt { get; private set; }
}
