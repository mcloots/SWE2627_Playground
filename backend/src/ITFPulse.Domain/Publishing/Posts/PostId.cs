namespace ITFPulse.Domain.Publishing.Posts;

public readonly record struct PostId(Guid Value)
{
    public static PostId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}
