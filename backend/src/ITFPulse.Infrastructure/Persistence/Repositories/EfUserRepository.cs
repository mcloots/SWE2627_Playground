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
