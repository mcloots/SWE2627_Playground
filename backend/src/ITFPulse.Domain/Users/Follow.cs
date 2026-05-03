namespace ITFPulse.Domain.Users
{
    public class Follow
    {
        public Guid Id { get; private set; }
        public Guid FollowerId { get; private set; }
        public Guid FollowedId { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        public Follow(Guid id, Guid followerId, Guid followedId, DateTimeOffset createdAt)
        {
            if (followerId == followedId)
                throw new ArgumentException("A user cannot follow themselves.");

            Id = id;
            FollowerId = followerId;
            FollowedId = followedId;
            CreatedAt = createdAt;
        }
    }
}
