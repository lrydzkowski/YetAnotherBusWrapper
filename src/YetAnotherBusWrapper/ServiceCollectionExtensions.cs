using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Clients;
using YetAnotherBusWrapper.Consuming;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Provisioning;
using YetAnotherBusWrapper.Registration;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddYetAnotherBusWrapper(
        this IServiceCollection services,
        Action<YetAnotherBusWrapperBuilder> configure
    )
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        YetAnotherBusWrapperRegistry registry = services.GetOrAddRegistry();
        services.AddCoreServices(registry);
        configure(new YetAnotherBusWrapperBuilder(services, registry));
        services.ConfigureHostedService(registry);

        return services;
    }

    private static void AddCoreServices(this IServiceCollection services, YetAnotherBusWrapperRegistry registry)
    {
        services.AddOptions();
        services.AddOptions<ShutdownOptions>().ValidateOnStart();
        services.TryAddSingleInstanceOptions<NamespaceOptions>((_, _) => { });
        services.TryAddSingleInstanceOptions<QueueOptions>((name, options) => options.QueueName ??= name);
        services.TryAddSingleInstanceOptions<QueueConsumerOptions>((_, _) => { });
        services.TryAddSingleInstanceOptions<TopicOptions>((name, options) => options.TopicName ??= name);
        services.TryAddSingleInstanceOptions<SubscriptionOptions>(
            (name, options) => options.SubscriptionName ??= registry.FindSubscription(name)?.SubscriptionLogicalName
        );
        services.TryAddSingleton<EntityOptionsStore>();
        services.TryAddSingleton<EntityEnabledReader>();
        services.TryAddSingleton<UsedNamespaceValidator>();
        services.TryAddSingleton<NamespaceClientProvider>();
        services.TryAddSingleton<EntityClientProvider>();
        services.TryAdd(ApplicationSerializerDescriptor.Create<JsonMessageSerializer>());
        services.TryAddSingleton<IInstanceNameProvider, ProcessInstanceNameProvider>();
        services.TryAddSingleton<EntityNameResolver>();
        services.TryAddSingleton<EntityNameCollisionValidator>();
        services.TryAddSingleton<StartupEntityLogger>();
        services.TryAddSingleton<ServiceBusSenderFactory>();
        services.TryAddSingleton<ServiceBusProcessorFactory>();
        services.TryAddSingleton<QueueProvisioner>();
        services.TryAddSingleton<TopicProvisioner>();
        services.TryAddSingleton<SubscriptionProvisioner>();
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<NamespaceOptions>, NamespaceOptionsValidator>()
        );
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<QueueOptions>, QueueOptionsValidator>()
        );
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<QueueConsumerOptions>, QueueConsumerOptionsValidator>()
        );
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<TopicOptions>, TopicOptionsValidator>()
        );
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<SubscriptionOptions>, SubscriptionOptionsValidator>()
        );
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<ShutdownOptions>, ShutdownOptionsValidator>()
        );
    }

    private static void TryAddSingleInstanceOptions<TOptions>(
        this IServiceCollection services,
        Action<string, TOptions> applyDefaults
    )
        where TOptions : class
    {
        services.TryAddSingleton<IOptionsMonitor<TOptions>>(
            serviceProvider => new SingleInstanceOptionsMonitor<TOptions>(
                serviceProvider.GetRequiredService<IOptionsFactory<TOptions>>(),
                applyDefaults
            )
        );
    }

    private static void ConfigureHostedService(this IServiceCollection services, YetAnotherBusWrapperRegistry registry)
    {
        if (!registry.HostedServicesDisabled)
        {
            services.AddHostedService<YetAnotherBusWrapperHostedService>();

            return;
        }

        ServiceDescriptor? descriptor = services.FirstOrDefault(
            descriptor => descriptor.ServiceType == typeof(IHostedService)
                && descriptor.ImplementationType == typeof(YetAnotherBusWrapperHostedService)
        );
        if (descriptor is not null)
        {
            services.Remove(descriptor);
        }
    }

    private static YetAnotherBusWrapperRegistry GetOrAddRegistry(this IServiceCollection services)
    {
        ServiceDescriptor? descriptor = services.FirstOrDefault(
            descriptor => descriptor.ServiceType == typeof(YetAnotherBusWrapperRegistry)
        );
        if (descriptor?.ImplementationInstance is YetAnotherBusWrapperRegistry existingRegistry)
        {
            return existingRegistry;
        }

        YetAnotherBusWrapperRegistry registry = new();
        services.AddSingleton(registry);

        return registry;
    }
}
