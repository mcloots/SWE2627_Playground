using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Users;

namespace ITFPulse.Application.Follows
{
    public class GetFollowing
    {
        private readonly IFollowRepository _followRepository;

        public GetFollowing(IFollowRepository followRepository)
        {
            _followRepository = followRepository;
        }

        public IReadOnlyCollection<Follow> Execute(Guid followerId)
        {
            return _followRepository.GetFollowing(followerId);
        }
    }
}
