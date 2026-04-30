using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Users
{
    public class Bio
    {
        public string Value { get; }

        public Bio(string value)
        {
            Value = value ?? string.Empty;
        }
    }
}
