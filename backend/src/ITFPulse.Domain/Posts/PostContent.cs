using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Posts
{
    public class PostContent
    {
        public const int MaxLength = 500;

        public string Value { get; }

        public PostContent(string value)
        {
            var normalizedValue = value?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(normalizedValue))
                throw new ArgumentException("The content of a post cannot be empty.");

            if (normalizedValue.Length > MaxLength)
                throw new ArgumentException($"The content of a post cannot be longer than {MaxLength} characters.");

            if (!SocialTextPolicy.IsAllowed(normalizedValue))
                throw new ArgumentException("The content of a post contains characters that are not allowed.");

            Value = normalizedValue;
        }
    }
}
