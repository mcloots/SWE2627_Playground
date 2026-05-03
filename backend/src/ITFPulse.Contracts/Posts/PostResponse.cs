namespace ITFPulse.Contracts.Posts
{
    public record PostResponse(
        Guid Id,
        Guid AuthorId,
        string AuthorUserName,
        string AuthorDisplayName,
        string Content,
        DateTimeOffset CreatedAt,
        int LikeCount,
        bool LikedByCurrentUser,
        IReadOnlyCollection<CommentResponse> Comments
    );

    public record CommentResponse(
        Guid Id,
        Guid PostId,
        Guid AuthorId,
        string AuthorUserName,
        string AuthorDisplayName,
        string Content,
        DateTimeOffset CreatedAt,
        int LikeCount,
        bool LikedByCurrentUser
    );
}
