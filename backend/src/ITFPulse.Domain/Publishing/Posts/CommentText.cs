namespace ITFPulse.Domain.Publishing.Posts;

public sealed record CommentText
{
    public CommentText(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Comment text cannot be empty.", nameof(value));
        }

        Value = value.Trim();
    }

    public string Value { get; }

    public override string ToString() => Value;
}
