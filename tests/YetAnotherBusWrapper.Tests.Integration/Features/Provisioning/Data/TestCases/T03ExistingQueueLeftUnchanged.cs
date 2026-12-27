using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts and stops the host with CreateOnStartup enabled and MaxDeliveryCount 5 when the queue already exists with
// MaxDeliveryCount 3.
// Expect: No create options are built, the existing queue keeps MaxDeliveryCount 3 after start and stop, and an
// 'already exists' information log is written.
internal class T03ExistingQueueLeftUnchanged : IProvisioningTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "orders";

    public int? ExistingQueueMaxDeliveryCount => 3;

    public bool QueueCreatedDuringProvisioning => false;

    public bool StartCancelledDuringProvisioning => false;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.MaxDeliveryCount = 5;
    }

    public void ConfigureCreateOptions(CreateQueueOptions options)
    {
    }
}
