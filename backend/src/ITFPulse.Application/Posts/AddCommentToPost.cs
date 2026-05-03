using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Posts;

namespace ITFPulse.Application.Posts
{
    public record AddCommentToPostRequest(Guid PostId, Guid AuthorId, string Content);

    public class AddCommentToPost
    {
        private readonly IUserRepository _userRepository;
        private readonly IPostRepository _postRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AddCommentToPost(IUserRepository userRepository, IPostRepository postRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _postRepository = postRepository;
            _unitOfWork = unitOfWork;
        }

        public Comment Execute(AddCommentToPostRequest request)
        {
            _ = _userRepository.GetById(request.AuthorId) ?? throw new InvalidOperationException("Author does not exist.");
            _ = _postRepository.GetById(request.PostId) ?? throw new InvalidOperationException("Post does not exist.");

            var comment = new Comment(
                Guid.NewGuid(),
                request.PostId,
                request.AuthorId,
                new CommentContent(request.Content),
                DateTimeOffset.UtcNow);

            _postRepository.Add(comment);
            _unitOfWork.SaveChanges();

            return comment;
        }
    }
}
