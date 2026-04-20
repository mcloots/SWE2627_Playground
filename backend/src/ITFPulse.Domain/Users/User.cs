using ITFPulse.Domain.Notifications;
using ITFPulse.Domain.Posts;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Users
{
    internal class User
    {
        public Guid Id { get; private set; }
        public UserName UserName { get; private set; }
        public Email Email { get; private set; }
        public Profile? Profile { get; private set; }

        private readonly List<Post> _posts = [];
        public IReadOnlyCollection<Post> Posts => _posts.AsReadOnly();

        private readonly List<Notification> _notifications = [];
        public IReadOnlyCollection<Notification> Notifications => _notifications.AsReadOnly();

        public User(Guid id, UserName userName, Email email)
        {
            Id = id;
            UserName = userName;
            Email = email;
        }

        public void AddPost(Post post)
        {
            _posts.Add(post);
        }
    }
}
