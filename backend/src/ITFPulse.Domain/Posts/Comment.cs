using ITFPulse.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Posts
{
    public class Comment
    {
        public Guid Id { get; private set; }
        public CommentContent CommentContent { get; private set; }
    }
}
