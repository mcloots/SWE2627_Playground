using ITFPulse.Application.Users;
using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Contracts.Posts;
using ITFPulse.Contracts.Users;
using Microsoft.AspNetCore.Mvc;

namespace ITFPulse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly CreateUserFromIdentity _createUserFromIdentity;
        private readonly GetUsers _getUsers;
        private readonly GetUsersByIds _getUsersByIds;
        private readonly ITFPulse.Application.Posts.GetFeed _getFeed;
        private readonly IPostRepository _postRepository;

        public UsersController(
            CreateUserFromIdentity createUserFromIdentity,
            GetUsers getUsers,
            GetUsersByIds getUsersByIds,
            ITFPulse.Application.Posts.GetFeed getFeed,
            IPostRepository postRepository)
        {
            _createUserFromIdentity = createUserFromIdentity;
            _getUsers = getUsers;
            _getUsersByIds = getUsersByIds;
            _getFeed = getFeed;
            _postRepository = postRepository;
        }

        [HttpGet]
        public ActionResult<IReadOnlyCollection<UserResponse>> GetAll([FromQuery] int limit = 50)
        {
            var maxCount = Math.Clamp(limit, 1, 100);
            var users = _getUsers.Execute(maxCount)
                .Select(user => new UserResponse(
                    user.Id,
                    user.ExternalUserId.Value,
                    user.UserName.Value,
                    user.Email.Value,
                    user.DisplayName.Value))
                .ToList();

            return Ok(users);
        }

        [HttpGet("{userId:guid}/feed")]
        public ActionResult<IReadOnlyCollection<PostResponse>> GetFeed(Guid userId)
        {
            var feedPosts = _getFeed.Execute(userId);
            var postIds = feedPosts.Select(post => post.Id).ToList();
            var comments = _postRepository.GetCommentsForPosts(postIds);
            var postLikes = _postRepository.GetPostLikesForPosts(postIds);
            var commentLikes = _postRepository.GetCommentLikesForComments(comments.Select(comment => comment.Id).ToList());
            var authorIds = feedPosts
                .Select(post => post.AuthorId)
                .Concat(comments.Select(comment => comment.AuthorId))
                .Distinct()
                .ToList();
            var usersById = _getUsersByIds.Execute(authorIds).ToDictionary(user => user.Id);

            var posts = feedPosts
                .Select(post =>
                {
                    var author = usersById[post.AuthorId];
                    var postComments = comments
                        .Where(comment => comment.PostId == post.Id)
                        .Select(comment =>
                        {
                            var commentAuthor = usersById[comment.AuthorId];

                            return new CommentResponse(
                                comment.Id,
                                comment.PostId,
                                comment.AuthorId,
                                commentAuthor.UserName.Value,
                                commentAuthor.DisplayName.Value,
                                comment.CommentContent.Value,
                                comment.CreatedAt,
                                commentLikes.Count(like => like.CommentId == comment.Id),
                                commentLikes.Any(like => like.CommentId == comment.Id && like.UserId == userId));
                        })
                        .ToList();

                    return new PostResponse(
                        post.Id,
                        post.AuthorId,
                        author.UserName.Value,
                        author.DisplayName.Value,
                        post.PostContent.Value,
                        post.CreatedAt,
                        postLikes.Count(like => like.PostId == post.Id),
                        postLikes.Any(like => like.PostId == post.Id && like.UserId == userId),
                        postComments);
                })
                .ToList();

            return Ok(posts);
        }

        [HttpPost("from-identity")]
        public ActionResult<UserResponse> CreateFromIdentity(
            CreateUserFromIdentityRequest request)
        {
            var user = _createUserFromIdentity.Execute(request);

            var response = new UserResponse(
                user.Id,
                user.ExternalUserId.Value,
                user.UserName.Value,
                user.Email.Value,
                user.DisplayName.Value
            );

            return Ok(response);
        }
    }
}
