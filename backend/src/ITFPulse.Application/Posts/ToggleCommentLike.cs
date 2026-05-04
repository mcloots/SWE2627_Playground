using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Posts;

namespace ITFPulse.Application.Posts
{
    public record ToggleCommentLikeRequest(Guid CommentId, Guid UserId);

    public class ToggleCommentLike
    {
        private readonly IUserRepository _userRepository;
        private readonly IPostRepository _postRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ToggleCommentLike(IUserRepository userRepository, IPostRepository postRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _postRepository = postRepository;
            _unitOfWork = unitOfWork;
        }

        public bool Execute(ToggleCommentLikeRequest request)
        {
            _ = _userRepository.GetById(request.UserId) ?? throw new InvalidOperationException("User does not exist.");
            var comment = _postRepository.GetCommentById(request.CommentId)
                ?? throw new InvalidOperationException("Comment does not exist.");

            var existingLike = _postRepository.GetCommentLike(request.CommentId, request.UserId);
            if (existingLike is not null)
            {
                _postRepository.Remove(existingLike);
                _unitOfWork.SaveChanges();
                return false;
            }

            _postRepository.Add(CommentLike.Create(Guid.NewGuid(), comment, request.UserId, DateTimeOffset.UtcNow));
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
