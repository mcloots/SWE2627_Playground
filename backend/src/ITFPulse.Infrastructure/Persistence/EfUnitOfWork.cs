using ITFPulse.Application.Abstractions.Persistence;

namespace ITFPulse.Infrastructure.Persistence
{
    public class EfUnitOfWork : IUnitOfWork
    {
        private readonly ITFPulseDbContext _dbContext;

        public EfUnitOfWork(ITFPulseDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void SaveChanges()
        {
            _dbContext.SaveChanges();
        }
    }
}
