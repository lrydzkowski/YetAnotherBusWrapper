using YetAnotherBusWrapper.Naming;

namespace YetAnotherBusWrapper.Sample.Api.ServiceBus;

internal sealed class ConfiguredInstanceNameProvider : IInstanceNameProvider
{
    private readonly string _instanceName;

    public ConfiguredInstanceNameProvider(string instanceName)
    {
        _instanceName = instanceName;
    }

    public string GetInstanceName()
    {
        return _instanceName;
    }
}
