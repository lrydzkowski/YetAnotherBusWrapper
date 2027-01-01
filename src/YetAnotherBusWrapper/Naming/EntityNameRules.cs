namespace YetAnotherBusWrapper.Naming;

internal static class EntityNameRules
{
    private const int MaxQueueOrTopicNameLength = 260;
    private const int MaxSubscriptionNameLength = 50;
    private const string QueueOrTopicNameSeparators = "-._/";
    private const string SubscriptionNameSeparators = "-._";

    public static int GetMaxLength(EntityKind kind)
    {
        return kind == EntityKind.Subscription ? MaxSubscriptionNameLength : MaxQueueOrTopicNameLength;
    }

    public static string TrimEndSeparators(string name)
    {
        return name.TrimEnd(QueueOrTopicNameSeparators.ToCharArray());
    }

    public static IEnumerable<string> GetBrokenRules(EntityKind kind, string name)
    {
        int maxLength = GetMaxLength(kind);
        if (name.Length > maxLength)
        {
            yield return $"must have at most {maxLength} characters";
        }

        string separators = kind == EntityKind.Subscription ? SubscriptionNameSeparators : QueueOrTopicNameSeparators;
        if (!name.All(character => char.IsAsciiLetterOrDigit(character) || separators.Contains(character)))
        {
            yield return kind == EntityKind.Subscription
                ? "must contain only ASCII letters, digits, periods, hyphens, and underscores"
                : "must contain only ASCII letters, digits, periods, hyphens, underscores, and slashes";
        }

        if (!char.IsAsciiLetterOrDigit(name[0]) || !char.IsAsciiLetterOrDigit(name[^1]))
        {
            yield return "must start and end with an ASCII letter or digit";
        }
    }
}
