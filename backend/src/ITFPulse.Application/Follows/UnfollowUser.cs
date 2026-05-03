using ITFPulse.Application.Abstractions.Persistence;

namespace ITFPulse.Application.Follows
{
    public record UnfollowUserRequest(Guid FollowerId, Guid FollowedId);

    public class UnfollowUser
    {
        private readonly IFollowRepository _followRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UnfollowUser(IFollowRepository followRepository, IUnitOfWork unitOfWork)
        {
            _followRepository = followRepository;
            _unitOfWork = unitOfWork;
        }

        public void Execute(UnfollowUserRequest request)
        {
            var follow = _followRepository.Get(request.FollowerId, request.FollowedId);
            if (follow is null)
                return;

            _followRepository.Remove(follow);
            _unitOfWork.SaveChanges();
        }
    }
}
