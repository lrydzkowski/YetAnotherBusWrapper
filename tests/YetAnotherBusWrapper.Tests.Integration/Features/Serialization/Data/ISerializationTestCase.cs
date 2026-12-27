using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data;

public interface ISerializationTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    bool QueueExistsBeforeStart { get; }
    OrderPlaced Message { get; }
    void ConfigureBus(YetAnotherBusWrapperBuilder builder);
    ServiceBusMessage? CreateRawMessage();
}
