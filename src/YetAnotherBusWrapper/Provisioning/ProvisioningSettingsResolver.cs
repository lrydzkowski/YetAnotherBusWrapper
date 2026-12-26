using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Provisioning;

internal sealed class ProvisioningSettingsResolver
{
    private readonly EntityOptionsStore _optionsStore;

    public ProvisioningSettingsResolver(EntityOptionsStore optionsStore)
    {
        _optionsStore = optionsStore;
    }

    public ProvisioningSettings Resolve(QueueRegistration registration, QueueOptions options)
    {
        return Resolve(
            options.CreateOnStartup,
            options.FailStartupOnProvisioningError,
            registration.GetNamespaceName()
        );
    }

    public ProvisioningSettings Resolve(TopicRegistration registration, TopicOptions options)
    {
        return Resolve(
            options.CreateOnStartup,
            options.FailStartupOnProvisioningError,
            registration.GetNamespaceName()
        );
    }

    public ProvisioningSettings Resolve(SubscriptionRegistration registration, SubscriptionOptions options)
    {
        return Resolve(
            options.CreateOnStartup,
            options.FailStartupOnProvisioningError,
            registration.GetNamespaceName()
        );
    }

    private ProvisioningSettings Resolve(
        bool? createOnStartup,
        bool? failStartupOnProvisioningError,
        string namespaceName
    )
    {
        NamespaceOptions namespaceOptions = _optionsStore.GetNamespace(namespaceName);

        return new ProvisioningSettings(
            createOnStartup ?? namespaceOptions.CreateOnStartup,
            failStartupOnProvisioningError ?? namespaceOptions.FailStartupOnProvisioningError
        );
    }
}
