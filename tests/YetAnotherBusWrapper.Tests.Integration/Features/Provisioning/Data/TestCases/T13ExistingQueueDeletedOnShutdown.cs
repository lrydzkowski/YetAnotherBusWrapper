using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Creates the queue with MaxDeliveryCount 3 beforehand, then starts and stops the host with CreateOnStartup and
// DeleteOnShutdown enabled.
// Expect: The queue is logged as already existing and keeps MaxDeliveryCount 3 after start, and it is deleted on stop
// although the library didn't create it.
internal class T13ExistingQueueDeletedOnShutdown : IProvisioningTestCase
{
    public int TestCaseId => 13;

    public string QueueLogicalName => "orders";

    public int? ExistingQueueMaxDeliveryCount => 3;

    public bool QueueCreatedDuringProvisioning => false;

    public bool StartCancelledDuringProvisioning => false;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }

    public void ConfigureCreateOptions(CreateQueueOptions options)
    {
    }
}
