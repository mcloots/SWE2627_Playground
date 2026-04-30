using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Users
{
    public class DisplayName
    {
        public string Value { get; }

        public DisplayName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("DisplayName cannot be empty.");
            Value = value;
        }
    }
}
