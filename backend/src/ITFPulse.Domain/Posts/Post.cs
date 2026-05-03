using ITFPulse.Domain.Notifications;
using ITFPulse.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Posts
{
    public class Post
    {
        public Guid Id { get; private set; }
        public Guid AuthorId { get; private set; }
        public PostContent PostContent { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        private readonly List<Comment> _comments = [];
        public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();

        public Post(Guid id, Guid authorId, PostContent postContent, DateTimeOffset createdAt)
        {
            Id = id;
            AuthorId = authorId;
            PostContent = postContent;
            CreatedAt = createdAt;
        }

        public void AddComment(Comment comment)
        {
            _comments.Add(comment);
        }
    }
}
