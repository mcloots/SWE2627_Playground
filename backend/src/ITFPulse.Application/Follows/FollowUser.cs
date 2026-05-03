using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Users;

namespace ITFPulse.Application.Follows
{
    public record FollowUserRequest(Guid FollowerId, Guid FollowedId);

    public class FollowUser
    {
        private readonly IUserRepository _userRepository;
        private readonly IFollowRepository _followRepository;
        private readonly IUnitOfWork _unitOfWork;

        public FollowUser(
            IUserRepository userRepository,
            IFollowRepository followRepository,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _followRepository = followRepository;
            _unitOfWork = unitOfWork;
        }

        public Follow Execute(FollowUserRequest request)
        {
            _ = _userRepository.GetById(request.FollowerId)
                ?? throw new InvalidOperationException("Follower does not exist.");

            _ = _userRepository.GetById(request.FollowedId)
                ?? throw new InvalidOperationException("Followed user does not exist.");

            if (_followRepository.Exists(request.FollowerId, request.FollowedId))
                throw new InvalidOperationException("This follow already exists.");

            var follow = new Follow(
                Guid.NewGuid(),
                request.FollowerId,
                request.FollowedId,
                DateTimeOffset.UtcNow);

            _followRepository.Add(follow);
            _unitOfWork.SaveChanges();

            return follow;
        }
    }
}
