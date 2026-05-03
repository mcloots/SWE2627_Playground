namespace ITFPulse.Domain.Posts
{
    public class PostLike
    {
        public Guid Id { get; private set; }
        public Guid PostId { get; private set; }
        public Guid UserId { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        public PostLike(Guid id, Guid postId, Guid userId, DateTimeOffset createdAt)
        {
            Id = id;
            PostId = postId;
            UserId = userId;
            CreatedAt = createdAt;
        }
    }
}
