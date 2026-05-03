using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Posts;

namespace ITFPulse.Application.Posts
{
    public record CreatePostRequest(Guid AuthorId, string Content);

    public class CreatePost
    {
        private readonly IUserRepository _userRepository;
        private readonly IPostRepository _postRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePost(
            IUserRepository userRepository,
            IPostRepository postRepository,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _postRepository = postRepository;
            _unitOfWork = unitOfWork;
        }

        public Post Execute(CreatePostRequest request)
        {
            var author = _userRepository.GetById(request.AuthorId)
                ?? throw new InvalidOperationException("Author does not exist.");

            var post = new Post(
                Guid.NewGuid(),
                author.Id,
                new PostContent(request.Content),
                DateTimeOffset.UtcNow);

            _postRepository.Add(post);
            _unitOfWork.SaveChanges();

            return post;
        }
    }
}
