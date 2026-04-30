using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Users
{
    public class ProfilePictureUrl
    {
        public string Value { get; }

        public ProfilePictureUrl(string value)
        {
            Value = value ?? string.Empty;
        }
    }
}
