using System.Runtime.CompilerServices;
using Azure.Core;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;

namespace YetAnotherBusWrapper.Connections;

internal sealed record TokenCredentialConnection(string FullyQualifiedNamespace, TokenCredential Credential)
    : ServiceBusConnection
{
    public override string Description => "namespace and credential instance";

    public bool Equals(TokenCredentialConnection? other)
    {
        return other is not null
            && string.Equals(FullyQualifiedNamespace, other.FullyQualifiedNamespace, StringComparison.OrdinalIgnoreCase)
            && ReferenceEquals(Credential, other.Credential);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            StringComparer.OrdinalIgnoreCase.GetHashCode(FullyQualifiedNamespace),
            RuntimeHelpers.GetHashCode(Credential)
        );
    }

    public override ServiceBusClient CreateClient(ServiceBusClientOptions options)
    {
        return new ServiceBusClient(FullyQualifiedNamespace, Credential, options);
    }

    public override ServiceBusAdministrationClient CreateAdministrationClient(
        ServiceBusAdministrationClientOptions options
    )
    {
        return new ServiceBusAdministrationClient(FullyQualifiedNamespace, Credential, options);
    }
}
