using System.Collections.Concurrent;
using Microsoft.Extensions.Options;

namespace YetAnotherBusWrapper.Options;

internal sealed class SingleInstanceOptionsMonitor<TOptions> : IOptionsMonitor<TOptions>
    where TOptions : class
{
    private readonly Action<string, TOptions> _applyDefaults;
    private readonly ConcurrentDictionary<string, Lazy<TOptions>> _instances = new(StringComparer.Ordinal);
    private readonly IOptionsFactory<TOptions> _optionsFactory;

    public SingleInstanceOptionsMonitor(
        IOptionsFactory<TOptions> optionsFactory,
        Action<string, TOptions> applyDefaults
    )
    {
        _optionsFactory = optionsFactory;
        _applyDefaults = applyDefaults;
    }

    public TOptions CurrentValue => Get(Microsoft.Extensions.Options.Options.DefaultName);

    public TOptions Get(string? name)
    {
        string instanceName = name ?? Microsoft.Extensions.Options.Options.DefaultName;
        Lazy<TOptions> instance = _instances.GetOrAdd(
            instanceName,
            key => new Lazy<TOptions>(() => CreateInstance(key))
        );
        try
        {
            return instance.Value;
        }
        catch
        {
            _instances.TryRemove(new KeyValuePair<string, Lazy<TOptions>>(instanceName, instance));
            throw;
        }
    }

    public IDisposable? OnChange(Action<TOptions, string?> listener)
    {
        return null;
    }

    private TOptions CreateInstance(string name)
    {
        TOptions options = _optionsFactory.Create(name);
        _applyDefaults(name, options);

        return options;
    }
}
