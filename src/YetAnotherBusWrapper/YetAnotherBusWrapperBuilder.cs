using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper;

public sealed class YetAnotherBusWrapperBuilder
{
    private readonly EntityRegistrar _registrar;
    private readonly YetAnotherBusWrapperRegistry _registry;

    internal YetAnotherBusWrapperBuilder(IServiceCollection services, YetAnotherBusWrapperRegistry registry)
    {
        Services = services;
        _registry = registry;
        _registrar = new EntityRegistrar(services, registry);
    }

    public IServiceCollection Services { get; }

    public OptionsBuilder<ShutdownOptions> Shutdown => Services.AddOptions<ShutdownOptions>();

    public OptionsBuilder<NamespaceOptions> AddNamespace()
    {
        return _registrar.AddNamespace(NamespaceNames.Default);
    }

    public OptionsBuilder<NamespaceOptions> AddNamespace(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return _registrar.AddNamespace(name);
    }

    public YetAnotherBusWrapperBuilder AddQueue<TMessage>(
        string logicalEntityName,
        Action<QueueBuilder<TMessage>>? configure = null
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(logicalEntityName);

        QueueBuilder<TMessage> queue = _registrar.AddQueue<TMessage>(logicalEntityName);
        configure?.Invoke(queue);

        return this;
    }

    public YetAnotherBusWrapperBuilder AddTopic<TMessage>(
        string logicalEntityName,
        Action<TopicBuilder<TMessage>>? configure = null
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(logicalEntityName);

        TopicBuilder<TMessage> topic = _registrar.AddTopic<TMessage>(logicalEntityName);
        configure?.Invoke(topic);

        return this;
    }

    public YetAnotherBusWrapperBuilder ConfigureJsonSerializerOptions(Action<JsonSerializerOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        Services.Configure<MessageSerializerOptions>(options => configure(options.JsonSerializerOptions));

        return this;
    }

    public YetAnotherBusWrapperBuilder UseMessageSerializer<TSerializer>()
        where TSerializer : class, IMessageSerializer
    {
        Services.Replace(ApplicationSerializerDescriptor.Create<TSerializer>());

        return this;
    }

    public YetAnotherBusWrapperBuilder UseInstanceNameProvider<TProvider>()
        where TProvider : class, IInstanceNameProvider
    {
        Services.Replace(ServiceDescriptor.Singleton<IInstanceNameProvider, TProvider>());

        return this;
    }

    public YetAnotherBusWrapperBuilder UseInstanceNameProvider(IInstanceNameProvider instanceNameProvider)
    {
        ArgumentNullException.ThrowIfNull(instanceNameProvider);

        Services.Replace(ServiceDescriptor.Singleton(instanceNameProvider));

        return this;
    }

    public YetAnotherBusWrapperBuilder DisableHostedServices()
    {
        _registry.DisableHostedServices();

        return this;
    }
}
