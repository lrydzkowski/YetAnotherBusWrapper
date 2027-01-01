using System.Text.RegularExpressions;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;

namespace YetAnotherBusWrapper.Tests.Integration.Common.Services;

internal sealed partial class InstanceSuffixReplacer
{
    private readonly List<CapturedLogDto> _logs;
    private readonly List<string> _suffixes;

    public InstanceSuffixReplacer(List<CapturedLogDto> logs)
    {
        _logs = logs;
        _suffixes = logs.SelectMany(log => RandomSuffixRegex().Matches(log.Message))
            .Select(match => match.Value)
            .Distinct()
            .ToList();
    }

    public List<CapturedLogDto> GetLogs()
    {
        return _logs.Select(log => log with { Message = Replace(log.Message) }).ToList();
    }

    public List<string> ReplaceInEntityNames(IEnumerable<string> entityNames)
    {
        return entityNames.Select(Replace).Order(StringComparer.Ordinal).ToList();
    }

    private string Replace(string text)
    {
        return RandomSuffixRegex().Replace(text, match => $"{{Suffix_{GetSuffixNumber(match.Value)}}}");
    }

    private int GetSuffixNumber(string suffix)
    {
        int index = _suffixes.IndexOf(suffix);
        if (index < 0)
        {
            throw new InvalidOperationException($"Instance suffix '{suffix}' isn't in the logs.");
        }

        return index + 1;
    }

    [GeneratedRegex("(?<=-)[0-9a-f]{16}(?![0-9A-Za-z-])")]
    private static partial Regex RandomSuffixRegex();
}
