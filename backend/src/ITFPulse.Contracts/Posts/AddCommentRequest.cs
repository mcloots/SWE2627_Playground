namespace ITFPulse.Contracts.Posts
{
    public record AddCommentRequest(Guid AuthorId, string Content);
}
