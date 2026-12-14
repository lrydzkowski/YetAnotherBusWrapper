namespace YetAnotherBusWrapper.Connections;

internal sealed record EntityConnections(ServiceBusConnection Main, ServiceBusConnection Administration);
