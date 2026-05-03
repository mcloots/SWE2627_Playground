using ITFPulse.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Posts
{
    public class Comment
    {
        public Guid Id { get; private set; }
        public Guid PostId { get; private set; }
        public Guid AuthorId { get; private set; }
        public CommentContent CommentContent { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        public Comment(Guid id, Guid postId, Guid authorId, CommentContent commentContent, DateTimeOffset createdAt)
        {
            Id = id;
            PostId = postId;
            AuthorId = authorId;
            CommentContent = commentContent;
            CreatedAt = createdAt;
        }
    }
}
