using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper;

public sealed class SubscriptionBuilder
{
    private Action<CreateSubscriptionOptions>? _configureCreateOptions;

    internal SubscriptionBuilder(OptionsBuilder<SubscriptionOptions> options)
    {
        Options = options;
    }

    public OptionsBuilder<SubscriptionOptions> Options { get; }

    public SubscriptionBuilder ConfigureCreateOptions(Action<CreateSubscriptionOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        _configureCreateOptions += configure;

        return this;
    }

    internal void ApplyCreateOptions(CreateSubscriptionOptions createOptions)
    {
        _configureCreateOptions?.Invoke(createOptions);
    }
}
