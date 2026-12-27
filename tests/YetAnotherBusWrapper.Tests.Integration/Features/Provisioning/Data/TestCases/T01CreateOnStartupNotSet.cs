using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts and stops the host with a queue registration that leaves CreateOnStartup unset and the queue absent.
// Expect: The host starts and stops, no create options are built, the queue does not exist after start or stop, and
// nothing is logged.
internal class T01CreateOnStartupNotSet : IProvisioningTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "orders";

    public int? ExistingQueueMaxDeliveryCount => null;

    public bool QueueCreatedDuringProvisioning => false;

    public bool StartCancelledDuringProvisioning => false;

    public void ConfigureQueue(QueueOptions options)
    {
    }

    public void ConfigureCreateOptions(CreateQueueOptions options)
    {
    }
}
