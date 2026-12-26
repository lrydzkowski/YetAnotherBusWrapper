namespace YetAnotherBusWrapper.Provisioning;

internal sealed record ProvisioningSettings(bool CreateOnStartup, bool FailStartupOnProvisioningError);
