namespace ITFPulse.Domain.Posts
{
    public static class SocialTextPolicy
    {
        private const string AllowedPunctuation = ".,!?;:'\"()@+-_/";

        public static bool IsAllowed(string value)
        {
            return value.All(character =>
                char.IsLetterOrDigit(character) ||
                char.IsWhiteSpace(character) ||
                AllowedPunctuation.Contains(character));
        }
    }
}
