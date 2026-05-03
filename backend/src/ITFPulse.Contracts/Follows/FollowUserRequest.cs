namespace ITFPulse.Contracts.Follows
{
    public record FollowUserRequest(Guid FollowerId, Guid FollowedId);
}
