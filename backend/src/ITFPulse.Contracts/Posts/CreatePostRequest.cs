namespace ITFPulse.Contracts.Posts
{
    public record CreatePostRequest(Guid AuthorId, string Content);
}
