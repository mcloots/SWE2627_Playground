namespace ITFPulse.Domain.Posts
{
    public class CommentLike
    {
        public Guid Id { get; private set; }
        public Guid CommentId { get; private set; }
        public Guid UserId { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        public CommentLike(Guid id, Guid commentId, Guid userId, DateTimeOffset createdAt)
        {
            Id = id;
            CommentId = commentId;
            UserId = userId;
            CreatedAt = createdAt;
        }
    }
}
