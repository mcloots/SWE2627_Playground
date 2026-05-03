using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Users;

namespace ITFPulse.Infrastructure.Persistence.Repositories
{
    public class EfFollowRepository : IFollowRepository
    {
        private readonly ITFPulseDbContext _dbContext;

        public EfFollowRepository(ITFPulseDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IReadOnlyCollection<Follow> GetFollowing(Guid followerId)
        {
            return _dbContext.Follows
                .Where(follow => follow.FollowerId == followerId)
                .OrderByDescending(follow => follow.CreatedAt)
                .ToList();
        }

        public bool Exists(Guid followerId, Guid followedId)
        {
            return _dbContext.Follows.Any(
                follow => follow.FollowerId == followerId && follow.FollowedId == followedId);
        }

        public Follow? Get(Guid followerId, Guid followedId)
        {
            return _dbContext.Follows.SingleOrDefault(
                follow => follow.FollowerId == followerId && follow.FollowedId == followedId);
        }

        public void Add(Follow follow)
        {
            _dbContext.Follows.Add(follow);
        }

        public void Remove(Follow follow)
        {
            _dbContext.Follows.Remove(follow);
        }
    }
}
