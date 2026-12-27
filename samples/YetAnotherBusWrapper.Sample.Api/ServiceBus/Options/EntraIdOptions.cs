namespace YetAnotherBusWrapper.Sample.Api.ServiceBus.Options;

internal sealed class EntraIdOptions
{
    public const string Position = "ServiceBusEntraId";

    public const string NamespaceName = "entra-id";

    public string? FullyQualifiedNamespace { get; init; }

    public string? TenantId { get; init; }

    public string? ClientId { get; init; }

    public string? ClientSecret { get; init; }

    public string? AdministrationClientId { get; init; }

    public string? AdministrationClientSecret { get; init; }

    public bool HasAdministrationIdentity =>
        !string.IsNullOrWhiteSpace(AdministrationClientId) && !string.IsNullOrWhiteSpace(AdministrationClientSecret);
}
