using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Domain.Users
{
    public class Profile
    {
        public Guid Id { get; private set; }
        public Bio Bio { get; private set; }
        public ProfilePictureUrl ProfilePictureUrl { get; private set; }

        public Profile(Guid id, Bio bio, ProfilePictureUrl profilePictureUrl)
        {
            Id = id;
            Bio = bio;
            ProfilePictureUrl = profilePictureUrl;
        }
    }
}
