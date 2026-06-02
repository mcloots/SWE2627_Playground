using ITFPulse.Domain.Publishing.Posts;

namespace ITFPulse.Application.Publishing.Posts;

public interface IPostRepository
{
    Task AddAsync(Post post, CancellationToken cancellationToken = default);
}
