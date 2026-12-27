using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data;

public record NamespacesOrder(string SenderKey, OrderPlaced Order, int ExpectedDeliveryCount);
