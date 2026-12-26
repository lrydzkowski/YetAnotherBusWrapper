namespace YetAnotherBusWrapper.Connections;

internal sealed record NamespaceConnections(ServiceBusConnection Main, ServiceBusConnection Administration);
