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
        private readonly IUnitOfWork _unitOfWork;

        public CreateUserFromIdentity(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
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
            var displayName = new DisplayName(request.UserName);

            var user = new User(
                Guid.NewGuid(),
                externalUserId,
                userName,
                email,
                displayName
            );

            var defaultProfile = new Profile(
                Guid.NewGuid(),
                new Bio(string.Empty),
                new ProfilePictureUrl(string.Empty)
            );

            user.SetProfile(defaultProfile);

            _userRepository.Add(user);
            _unitOfWork.SaveChanges();

            return user;
        }
    }
}
