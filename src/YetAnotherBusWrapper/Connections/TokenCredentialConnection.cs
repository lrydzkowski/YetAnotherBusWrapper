using Azure.Core;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;

namespace YetAnotherBusWrapper.Connections;

internal sealed class TokenCredentialConnection : ServiceBusConnection
{
    private readonly TokenCredential _credential;
    private readonly string _fullyQualifiedNamespace;

    public TokenCredentialConnection(string fullyQualifiedNamespace, TokenCredential credential)
    {
        _fullyQualifiedNamespace = fullyQualifiedNamespace;
        _credential = credential;
    }

    public override ServiceBusClient CreateClient(ServiceBusClientOptions options)
    {
        return new ServiceBusClient(_fullyQualifiedNamespace, _credential, options);
    }

    public override ServiceBusAdministrationClient CreateAdministrationClient(
        ServiceBusAdministrationClientOptions options
    )
    {
        return new ServiceBusAdministrationClient(_fullyQualifiedNamespace, _credential, options);
    }
}
