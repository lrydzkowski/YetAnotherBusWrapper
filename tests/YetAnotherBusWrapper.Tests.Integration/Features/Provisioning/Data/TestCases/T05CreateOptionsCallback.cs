using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts and stops the host with CreateOnStartup enabled and a create options callback that sets AutoDeleteOnIdle to 10
// minutes and LockDuration to 45 seconds.
// Expect: The create options include the callback values, the queue is created with a 45 second LockDuration, still
// exists after stop, and a 'Created queue' information log is written.
internal class T05CreateOptionsCallback : IProvisioningTestCase
{
    public int TestCaseId => 5;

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
        options.AutoDeleteOnIdle = TimeSpan.FromMinutes(10);
        options.LockDuration = TimeSpan.FromSeconds(45);
    }
}
