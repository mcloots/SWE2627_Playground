namespace ITFPulse.Contracts.Follows
{
    public record FollowResponse(
        Guid Id,
        Guid FollowerId,
        Guid FollowedId,
        string FollowedUserName,
        string FollowedDisplayName,
        DateTimeOffset CreatedAt
    );
}
