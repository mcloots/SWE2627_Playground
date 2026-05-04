using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Posts;
using Microsoft.EntityFrameworkCore;

namespace ITFPulse.Infrastructure.Persistence.Repositories
{
    public class EfPostRepository : IPostRepository
    {
        private readonly ITFPulseDbContext _dbContext;

        public EfPostRepository(ITFPulseDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IReadOnlyCollection<Post> GetAll()
        {
            return _dbContext.Posts
                .OrderByDescending(post => post.CreatedAt)
                .ToList();
        }

        public Post? GetById(Guid id)
        {
            return _dbContext.Posts.SingleOrDefault(post => post.Id == id);
        }

        public IReadOnlyCollection<Post> GetFeedForUser(Guid userId)
        {
            var followedUserIds = _dbContext.Follows
                .Where(follow => follow.FollowerId == userId)
                .Select(follow => follow.FollowedId);

            return _dbContext.Posts
                .Where(post => post.AuthorId == userId || followedUserIds.Contains(post.AuthorId))
                .OrderByDescending(post => post.CreatedAt)
                .ToList();
        }

        public IReadOnlyCollection<Comment> GetCommentsForPosts(IReadOnlyCollection<Guid> postIds)
        {
            return _dbContext.Comments
                .Where(comment => postIds.Contains(comment.PostId))
                .OrderBy(comment => comment.CreatedAt)
                .ToList();
        }

        public Comment? GetCommentById(Guid id)
        {
            return _dbContext.Comments.SingleOrDefault(comment => comment.Id == id);
        }

        public IReadOnlyCollection<PostLike> GetPostLikesForPosts(IReadOnlyCollection<Guid> postIds)
        {
            return _dbContext.PostLikes
                .Where(like => postIds.Contains(like.PostId))
                .ToList();
        }

        public IReadOnlyCollection<CommentLike> GetCommentLikesForComments(IReadOnlyCollection<Guid> commentIds)
        {
            return _dbContext.CommentLikes
                .Where(like => commentIds.Contains(like.CommentId))
                .ToList();
        }

        public PostLike? GetPostLike(Guid postId, Guid userId)
        {
            return _dbContext.PostLikes.SingleOrDefault(like => like.PostId == postId && like.UserId == userId);
        }

        public CommentLike? GetCommentLike(Guid commentId, Guid userId)
        {
            return _dbContext.CommentLikes.SingleOrDefault(like => like.CommentId == commentId && like.UserId == userId);
        }

        public void Add(Post post)
        {
            _dbContext.Posts.Add(post);
        }

        public void Add(Comment comment)
        {
            _dbContext.Comments.Add(comment);
        }

        public void Add(PostLike like)
        {
            _dbContext.PostLikes.Add(like);
        }

        public void Add(CommentLike like)
        {
            _dbContext.CommentLikes.Add(like);
        }

        public void Remove(PostLike like)
        {
            _dbContext.PostLikes.Remove(like);
        }

        public void Remove(CommentLike like)
        {
            _dbContext.CommentLikes.Remove(like);
        }
    }
}
