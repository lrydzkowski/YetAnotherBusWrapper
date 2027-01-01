namespace YetAnotherBusWrapper.Provisioning;

internal sealed record ProvisioningCandidate(
    bool? CreateOnStartup,
    bool? FailStartupOnProvisioningError,
    bool DeleteOnShutdown,
    bool UseInstanceSuffix,
    string NamespaceName,
    Func<IProvisionedEntity> CreateEntity
);
