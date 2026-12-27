using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data;

public interface IEntityNamesTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    string QueueName { get; }
    string InstanceName { get; }
    bool UseInstanceSuffix { get; }
    InstanceNameProviderSource InstanceNameProviderSource { get; }
    OrderPlaced Message { get; }

    void ConfigureQueue(QueueOptions options);
}
