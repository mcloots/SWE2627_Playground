using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Posts;

namespace ITFPulse.Application.Posts
{
    public record TogglePostLikeRequest(Guid PostId, Guid UserId);

    public class TogglePostLike
    {
        private readonly IUserRepository _userRepository;
        private readonly IPostRepository _postRepository;
        private readonly IUnitOfWork _unitOfWork;

        public TogglePostLike(IUserRepository userRepository, IPostRepository postRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _postRepository = postRepository;
            _unitOfWork = unitOfWork;
        }

        public bool Execute(TogglePostLikeRequest request)
        {
            _ = _userRepository.GetById(request.UserId) ?? throw new InvalidOperationException("User does not exist.");
            _ = _postRepository.GetById(request.PostId) ?? throw new InvalidOperationException("Post does not exist.");

            var existingLike = _postRepository.GetPostLike(request.PostId, request.UserId);
            if (existingLike is not null)
            {
                _postRepository.Remove(existingLike);
                _unitOfWork.SaveChanges();
                return false;
            }

            _postRepository.Add(new PostLike(Guid.NewGuid(), request.PostId, request.UserId, DateTimeOffset.UtcNow));
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
