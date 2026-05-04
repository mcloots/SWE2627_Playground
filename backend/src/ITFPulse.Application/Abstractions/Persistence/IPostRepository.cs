using ITFPulse.Domain.Posts;

namespace ITFPulse.Application.Abstractions.Persistence
{
    public interface IPostRepository
    {
        IReadOnlyCollection<Post> GetAll();
        Post? GetById(Guid id);
        IReadOnlyCollection<Post> GetFeedForUser(Guid userId);
        IReadOnlyCollection<Comment> GetCommentsForPosts(IReadOnlyCollection<Guid> postIds);
        Comment? GetCommentById(Guid id);
        IReadOnlyCollection<PostLike> GetPostLikesForPosts(IReadOnlyCollection<Guid> postIds);
        IReadOnlyCollection<CommentLike> GetCommentLikesForComments(IReadOnlyCollection<Guid> commentIds);
        PostLike? GetPostLike(Guid postId, Guid userId);
        CommentLike? GetCommentLike(Guid commentId, Guid userId);
        void Add(Post post);
        void Add(Comment comment);
        void Add(PostLike like);
        void Add(CommentLike like);
        void Remove(PostLike like);
        void Remove(CommentLike like);
    }
}
