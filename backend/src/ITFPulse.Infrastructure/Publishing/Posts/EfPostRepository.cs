using ITFPulse.Application.Publishing.Posts;
using ITFPulse.Domain.Publishing.Posts;
using ITFPulse.Infrastructure.Persistence.Publishing;

namespace ITFPulse.Infrastructure.Publishing.Posts;

public sealed class EfPostRepository : IPostRepository
{
    private readonly PublishingDbContext _dbContext;

    public EfPostRepository(PublishingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Post post, CancellationToken cancellationToken = default)
    {
        await _dbContext.Posts.AddAsync(post, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
