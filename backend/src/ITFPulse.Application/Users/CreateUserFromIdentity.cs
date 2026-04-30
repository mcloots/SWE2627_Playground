using System;
using System.Collections.Generic;
using System.Text;
using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Users;

namespace ITFPulse.Application.Users
{
    public record CreateUserFromIdentityRequest(
        string ExternalUserId,
        string Email,
        string UserName
    );

    public class CreateUserFromIdentity
    {
        private readonly IUserRepository _userRepository;

        public CreateUserFromIdentity(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User Execute(CreateUserFromIdentityRequest request)
        {
            var externalUserId = new ExternalUserId(request.ExternalUserId);

            var existingUser = _userRepository.GetByExternalUserId(externalUserId);

            if (existingUser is not null)
            {
                return existingUser;
            }

            var email = new Email(request.Email);
            var userName = new UserName(request.UserName);

            var user = new User(
                Guid.NewGuid(),
                externalUserId,
                userName,
                email
            );

            var defaultProfile = new Profile(
                Guid.NewGuid(),
                new Bio(string.Empty),
                new ProfilePictureUrl(string.Empty)
            );

            user.SetProfile(defaultProfile);

            _userRepository.Add(user);

            return user;
        }
    }
}
