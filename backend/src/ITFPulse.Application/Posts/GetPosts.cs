using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Posts;

namespace ITFPulse.Application.Posts
{
    public class GetPosts
    {
        private readonly IPostRepository _postRepository;

        public GetPosts(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public IReadOnlyCollection<Post> Execute()
        {
            return _postRepository.GetAll();
        }
    }
}
