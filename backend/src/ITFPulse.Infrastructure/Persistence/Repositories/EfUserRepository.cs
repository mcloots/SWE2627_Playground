using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace ITFPulse.Infrastructure.Persistence.Repositories
{
    public class EfUserRepository : IUserRepository
    {
        private readonly ITFPulseDbContext _dbContext;

        public EfUserRepository(ITFPulseDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IReadOnlyCollection<User> GetAll(int maxCount)
        {
            return _dbContext.Users
                .OrderBy(user => user.UserName)
                .Take(maxCount)
                .ToList();
        }

        public User? GetById(Guid id)
        {
            return _dbContext.Users.SingleOrDefault(user => user.Id == id);
        }

        public IReadOnlyCollection<User> GetByIds(IReadOnlyCollection<Guid> ids)
        {
            return _dbContext.Users
                .Where(user => ids.Contains(user.Id))
                .ToList();
        }

        public User? GetByExternalUserId(ExternalUserId externalUserId)
        {
            return _dbContext.Users.SingleOrDefault(
                user => user.ExternalUserId == externalUserId
            );
        }

        public void Add(User user)
        {
            _dbContext.Users.Add(user);
        }
    }
}
