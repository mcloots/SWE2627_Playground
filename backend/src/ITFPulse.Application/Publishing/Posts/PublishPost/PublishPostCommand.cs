namespace ITFPulse.Application.Publishing.Posts.PublishPost;

public sealed record PublishPostCommand(Guid AuthorId, string Content);
