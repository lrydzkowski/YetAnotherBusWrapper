using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts and stops the host with CreateOnStartup enabled and no other queue options set.
// Expect: The queue is created with default options (MaxDeliveryCount 10, no duplicate detection, 1 minute
// LockDuration), still exists after stop, and a 'Created queue' information log is written.
internal class T02CreateOnStartupWithDefaults : IProvisioningTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "orders";

    public int? ExistingQueueMaxDeliveryCount => null;

    public bool QueueCreatedDuringProvisioning => false;

    public bool StartCancelledDuringProvisioning => false;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void ConfigureCreateOptions(CreateQueueOptions options)
    {
    }
}
