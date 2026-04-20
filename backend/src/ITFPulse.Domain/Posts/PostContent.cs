using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Posts
{
    internal class PostContent
    {
        public string Value { get; }

        public PostContent(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("The content of a post cannot be empty.");

            Value = value;
        }
    }
}
