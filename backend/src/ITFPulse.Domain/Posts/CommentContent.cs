using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Posts
{
    internal class CommentContent
    {
        public string Value { get; }

        public CommentContent(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("The content of a comment cannot be empty.");

            Value = value;
        }
    }
}
