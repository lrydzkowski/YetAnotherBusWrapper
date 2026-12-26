using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Connections;

internal static class NamespaceConnectionResolver
{
    public static NamespaceConnections Resolve(NamespaceOptions options)
    {
        ServiceBusConnection main = ResolveMain(options);
        ServiceBusConnection administration = ResolveAdministration(options, main);

        return new NamespaceConnections(main, administration);
    }

    private static ServiceBusConnection ResolveMain(NamespaceOptions options)
    {
        if (!string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            return new ConnectionStringConnection(options.ConnectionString);
        }

        if (string.IsNullOrWhiteSpace(options.FullyQualifiedNamespace) || options.Credential is null)
        {
            throw new InvalidOperationException(
                "Namespace options set neither ConnectionString nor FullyQualifiedNamespace with Credential. "
                + "Options validation should have rejected them."
            );
        }

        return new TokenCredentialConnection(options.FullyQualifiedNamespace, options.Credential);
    }

    private static ServiceBusConnection ResolveAdministration(NamespaceOptions options, ServiceBusConnection main)
    {
        if (!string.IsNullOrWhiteSpace(options.AdministrationConnectionString))
        {
            return new ConnectionStringConnection(options.AdministrationConnectionString);
        }

        if (!string.IsNullOrWhiteSpace(options.FullyQualifiedNamespace)
            && options.AdministrationCredential is not null)
        {
            return new TokenCredentialConnection(options.FullyQualifiedNamespace, options.AdministrationCredential);
        }

        return main;
    }
}
