namespace YetAnotherBusWrapper.Provisioning;

internal sealed record ProvisioningCandidate(
    bool? CreateOnStartup,
    bool? FailStartupOnProvisioningError,
    bool DeleteOnShutdown,
    string NamespaceName,
    Func<IProvisionedEntity> CreateEntity
);
