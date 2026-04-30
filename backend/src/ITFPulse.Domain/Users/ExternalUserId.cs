using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Users
{
    public class ExternalUserId
    {
        public string Value { get; }

        public ExternalUserId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("ExternalUserId cannot be empty.");

            if (value.Length < 5)
                throw new ArgumentException(
                    "ExternalUserId is not valid.");

            Value = value;
        }
    }
}
