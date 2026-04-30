using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Users
{
    public class UserName
    {
        public string Value { get; }

        public UserName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("UserName cannot be empty.");

            if (value.Length < 3)
                throw new ArgumentException("UserName must be at least 3 characters.");

            Value = value;
        }
    }
}
