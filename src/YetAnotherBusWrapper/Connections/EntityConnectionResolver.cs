using Azure.Core;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Connections;

internal static class EntityConnectionResolver
{
    public static EntityConnections Resolve(QueueOptions options)
    {
        return Resolve(
            new ConnectionSettings(
                options.ConnectionString,
                options.FullyQualifiedNamespace,
                options.Credential,
                options.AdministrationConnectionString,
                options.AdministrationCredential
            )
        );
    }

    public static EntityConnections Resolve(TopicOptions options)
    {
        return Resolve(
            new ConnectionSettings(
                options.ConnectionString,
                options.FullyQualifiedNamespace,
                options.Credential,
                options.AdministrationConnectionString,
                options.AdministrationCredential
            )
        );
    }

    private static EntityConnections Resolve(ConnectionSettings settings)
    {
        ServiceBusConnection main = ResolveMain(settings);
        ServiceBusConnection administration = ResolveAdministration(settings, main);

        return new EntityConnections(main, administration);
    }

    private static ServiceBusConnection ResolveMain(ConnectionSettings settings)
    {
        if (!string.IsNullOrWhiteSpace(settings.ConnectionString))
        {
            return new ConnectionStringConnection(settings.ConnectionString);
        }

        if (string.IsNullOrWhiteSpace(settings.FullyQualifiedNamespace) || settings.Credential is null)
        {
            throw new InvalidOperationException(
                "Entity options set neither ConnectionString nor FullyQualifiedNamespace with Credential. "
                + "Options validation should have rejected them."
            );
        }

        return new TokenCredentialConnection(settings.FullyQualifiedNamespace, settings.Credential);
    }

    private static ServiceBusConnection ResolveAdministration(ConnectionSettings settings, ServiceBusConnection main)
    {
        if (!string.IsNullOrWhiteSpace(settings.AdministrationConnectionString))
        {
            return new ConnectionStringConnection(settings.AdministrationConnectionString);
        }

        if (!string.IsNullOrWhiteSpace(settings.FullyQualifiedNamespace)
            && settings.AdministrationCredential is not null)
        {
            return new TokenCredentialConnection(settings.FullyQualifiedNamespace, settings.AdministrationCredential);
        }

        return main;
    }

    private sealed record ConnectionSettings(
        string? ConnectionString,
        string? FullyQualifiedNamespace,
        TokenCredential? Credential,
        string? AdministrationConnectionString,
        TokenCredential? AdministrationCredential
    );
}
