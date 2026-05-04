namespace ITFPulse.Domain.Posts
{
    public class PostLike
    {
        public Guid Id { get; private set; }
        public Guid PostId { get; private set; }
        public Guid UserId { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        private PostLike()
        {
        }

        private PostLike(Guid id, Guid postId, Guid userId, DateTimeOffset createdAt)
        {
            Id = id;
            PostId = postId;
            UserId = userId;
            CreatedAt = createdAt;
        }

        public static PostLike Create(Guid id, Post post, Guid userId, DateTimeOffset createdAt)
        {
            if (post.AuthorId == userId)
                throw new InvalidOperationException("A user cannot like their own post.");

            return new PostLike(id, post.Id, userId, createdAt);
        }
    }
}
