using ITFPulse.Application.Posts;
using ITFPulse.Application.Users;
using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Contracts.Posts;
using Microsoft.AspNetCore.Mvc;

namespace ITFPulse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly CreatePost _createPost;
        private readonly GetPosts _getPosts;
        private readonly AddCommentToPost _addCommentToPost;
        private readonly TogglePostLike _togglePostLike;
        private readonly ToggleCommentLike _toggleCommentLike;
        private readonly IPostRepository _postRepository;
        private readonly GetUsersByIds _getUsersByIds;

        public PostsController(
            CreatePost createPost,
            GetPosts getPosts,
            AddCommentToPost addCommentToPost,
            TogglePostLike togglePostLike,
            ToggleCommentLike toggleCommentLike,
            IPostRepository postRepository,
            GetUsersByIds getUsersByIds)
        {
            _createPost = createPost;
            _getPosts = getPosts;
            _addCommentToPost = addCommentToPost;
            _togglePostLike = togglePostLike;
            _toggleCommentLike = toggleCommentLike;
            _postRepository = postRepository;
            _getUsersByIds = getUsersByIds;
        }

        [HttpGet]
        public ActionResult<IReadOnlyCollection<PostResponse>> GetAll()
        {
            return Ok(MapPosts(_getPosts.Execute(), currentUserId: null));
        }

        [HttpPost]
        public ActionResult<PostResponse> Create(ITFPulse.Contracts.Posts.CreatePostRequest request)
        {
            var post = _createPost.Execute(new ITFPulse.Application.Posts.CreatePostRequest(
                request.AuthorId,
                request.Content));

            return Ok(MapPosts([post], request.AuthorId).Single());
        }

        [HttpPost("{postId:guid}/comments")]
        public ActionResult<CommentResponse> AddComment(Guid postId, AddCommentRequest request)
        {
            var comment = _addCommentToPost.Execute(new AddCommentToPostRequest(
                postId,
                request.AuthorId,
                request.Content));

            var author = _getUsersByIds.Execute([comment.AuthorId]).Single();

            return Ok(new CommentResponse(
                comment.Id,
                comment.PostId,
                comment.AuthorId,
                author.UserName.Value,
                author.DisplayName.Value,
                comment.CommentContent.Value,
                comment.CreatedAt,
                0,
                false));
        }

        [HttpPost("{postId:guid}/likes")]
        public ActionResult TogglePostLike(Guid postId, ToggleLikeRequest request)
        {
            var liked = _togglePostLike.Execute(new TogglePostLikeRequest(postId, request.UserId));
            return Ok(new { liked });
        }

        [HttpPost("comments/{commentId:guid}/likes")]
        public ActionResult ToggleCommentLike(Guid commentId, ToggleLikeRequest request)
        {
            var liked = _toggleCommentLike.Execute(new ToggleCommentLikeRequest(commentId, request.UserId));
            return Ok(new { liked });
        }

        private IReadOnlyCollection<PostResponse> MapPosts(IReadOnlyCollection<ITFPulse.Domain.Posts.Post> posts, Guid? currentUserId)
        {
            if (posts.Count == 0)
                return [];

            var postIds = posts.Select(post => post.Id).ToList();
            var comments = _postRepository.GetCommentsForPosts(postIds);
            var postLikes = _postRepository.GetPostLikesForPosts(postIds);
            var commentIds = comments.Select(comment => comment.Id).ToList();
            var commentLikes = _postRepository.GetCommentLikesForComments(commentIds);
            var authorIds = posts
                .Select(post => post.AuthorId)
                .Concat(comments.Select(comment => comment.AuthorId))
                .Distinct()
                .ToList();
            var usersById = _getUsersByIds.Execute(authorIds).ToDictionary(user => user.Id);

            return posts.Select(post =>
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
                            currentUserId is not null && commentLikes.Any(like => like.CommentId == comment.Id && like.UserId == currentUserId));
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
                    currentUserId is not null && postLikes.Any(like => like.PostId == post.Id && like.UserId == currentUserId),
                    postComments);
            }).ToList();
        }
    }
}
