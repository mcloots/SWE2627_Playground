namespace ITFPulse.Domain.Posts
{
    public class CommentLike
    {
        public Guid Id { get; private set; }
        public Guid CommentId { get; private set; }
        public Guid UserId { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        private CommentLike()
        {
        }

        private CommentLike(Guid id, Guid commentId, Guid userId, DateTimeOffset createdAt)
        {
            Id = id;
            CommentId = commentId;
            UserId = userId;
            CreatedAt = createdAt;
        }

        public static CommentLike Create(Guid id, Comment comment, Guid userId, DateTimeOffset createdAt)
        {
            if (comment.AuthorId == userId)
                throw new InvalidOperationException("A user cannot like their own comment.");

            return new CommentLike(id, comment.Id, userId, createdAt);
        }
    }
}
