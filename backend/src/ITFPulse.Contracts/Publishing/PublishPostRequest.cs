namespace ITFPulse.Contracts.Publishing;

public sealed record PublishPostRequest(Guid AuthorId, string Content);
