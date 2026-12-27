using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data;

public interface IProvisioningTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    int? ExistingQueueMaxDeliveryCount { get; }
    bool QueueCreatedDuringProvisioning { get; }
    bool StartCancelledDuringProvisioning { get; }
    void ConfigureQueue(QueueOptions options);
    void ConfigureCreateOptions(CreateQueueOptions options);
}
