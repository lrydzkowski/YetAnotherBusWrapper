using System.Security.Cryptography;
using System.Text;

namespace YetAnotherBusWrapper.Sending;

public static class MessageIdBuilder
{
    private const int MaxLength = 128;

    public static string FromContent(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return Guid.NewGuid().ToString();
        }

        string normalizedContent = content.ToLowerInvariant();
        if (normalizedContent.Length <= MaxLength)
        {
            return normalizedContent;
        }

        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(normalizedContent)));
    }
}
