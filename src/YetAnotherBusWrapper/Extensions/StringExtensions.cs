namespace YetAnotherBusWrapper.Extensions;

internal static class StringExtensions
{
    public static bool EqualsOrdinal(this string? value, string? other)
    {
        return string.Equals(value, other, StringComparison.Ordinal);
    }

    public static bool EqualsOrdinalIgnoreCase(this string? value, string? other)
    {
        return string.Equals(value, other, StringComparison.OrdinalIgnoreCase);
    }

    public static string Truncate(this string value, int maxLength)
    {
        if (value.Length <= maxLength)
        {
            return value;
        }

        int length = char.IsSurrogatePair(value, maxLength - 1) ? maxLength - 1 : maxLength;

        return value[..length];
    }
}
