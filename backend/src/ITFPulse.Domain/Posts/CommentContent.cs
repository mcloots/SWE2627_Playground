using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Posts
{
    public class CommentContent
    {
        public const int MaxLength = 300;

        public string Value { get; }

        public CommentContent(string value)
        {
            var normalizedValue = value?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(normalizedValue))
                throw new ArgumentException("The content of a comment cannot be empty.");

            if (normalizedValue.Length > MaxLength)
                throw new ArgumentException($"The content of a comment cannot be longer than {MaxLength} characters.");

            if (!SocialTextPolicy.IsAllowed(normalizedValue))
                throw new ArgumentException("The content of a comment contains characters that are not allowed.");

            Value = normalizedValue;
        }
    }
}
