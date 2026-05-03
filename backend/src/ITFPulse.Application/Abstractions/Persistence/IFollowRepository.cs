using ITFPulse.Domain.Users;

namespace ITFPulse.Application.Abstractions.Persistence
{
    public interface IFollowRepository
    {
        IReadOnlyCollection<Follow> GetFollowing(Guid followerId);
        bool Exists(Guid followerId, Guid followedId);
        Follow? Get(Guid followerId, Guid followedId);
        void Add(Follow follow);
        void Remove(Follow follow);
    }
}
