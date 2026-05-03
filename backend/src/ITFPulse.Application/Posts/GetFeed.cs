using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Posts;

namespace ITFPulse.Application.Posts
{
    public class GetFeed
    {
        private readonly IPostRepository _postRepository;

        public GetFeed(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public IReadOnlyCollection<Post> Execute(Guid userId)
        {
            return _postRepository.GetFeedForUser(userId);
        }
    }
}
