using ITFPulse.Domain.Notifications;
using ITFPulse.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Posts
{
    internal class Post
    {
        public Guid Id { get; private set; }
        public PostContent PostContent { get; private set; }

        private readonly List<Comment> _comments = [];
        public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();

        public void AddComment(Comment comment)
        {
            _comments.Add(comment);
        }
    }
}
