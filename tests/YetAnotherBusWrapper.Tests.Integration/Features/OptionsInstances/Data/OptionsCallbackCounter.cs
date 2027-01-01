using System.Collections.Concurrent;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsInstances.Data;

public sealed class OptionsCallbackCounter
{
    private readonly ConcurrentDictionary<string, int> _runs = new(StringComparer.Ordinal);

    public void Count(string options)
    {
        _runs.AddOrUpdate(options, 1, (_, runs) => runs + 1);
    }

    internal List<OptionsCallbackRunsDto> GetRuns()
    {
        return _runs.OrderBy(run => run.Key, StringComparer.Ordinal)
            .Select(run => new OptionsCallbackRunsDto(run.Key, run.Value))
            .ToList();
    }
}
