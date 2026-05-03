using ITFPulse.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace ITFPulse.Infrastructure.Persistence
{
    public class ITFPulseDbContext : DbContext
    {
        public ITFPulseDbContext(DbContextOptions<ITFPulseDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ITFPulseDbContext).Assembly);
        }
    }
}
