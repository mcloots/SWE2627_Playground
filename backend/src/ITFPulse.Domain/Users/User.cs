using ITFPulse.Domain.Notifications;
using ITFPulse.Domain.Posts;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Users
{
    public class User
    {
        public Guid Id { get; private set; }
        public ExternalUserId ExternalUserId { get; private set; }
        public UserName UserName { get; private set; }
        public Email Email { get; private set; }
        public DisplayName DisplayName { get; private set; }
        public Profile? Profile { get; private set; }

        private readonly List<Post> _posts = [];
        public IReadOnlyCollection<Post> Posts => _posts.AsReadOnly();

        private readonly List<Notification> _notifications = [];
        public IReadOnlyCollection<Notification> Notifications => _notifications.AsReadOnly();

        public User(Guid id, ExternalUserId externalUserId, UserName userName, Email email)
            : this(id, externalUserId, userName, email, new DisplayName(userName.Value))
        {
        }

        public User(Guid id, ExternalUserId externalUserId, UserName userName, Email email, DisplayName displayName)
        {
            Id = id;
            ExternalUserId = externalUserId;
            UserName = userName;
            Email = email;
            DisplayName = displayName;
        }

        public void AddPost(Post post)
        {
            _posts.Add(post);
        }

        public void SetProfile(Profile profile)
        {
            Profile = profile;
        }
    }
}
