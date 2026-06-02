namespace ITFPulse.Domain.Publishing.Posts;

public sealed class Like
{
    private Like()
    {
    }

    internal Like(AuthorId authorId, DateTime likedAt)
    {
        AuthorId = authorId;
        LikedAt = likedAt;
    }

    public AuthorId AuthorId { get; private set; }
    public DateTime LikedAt { get; private set; }
}
