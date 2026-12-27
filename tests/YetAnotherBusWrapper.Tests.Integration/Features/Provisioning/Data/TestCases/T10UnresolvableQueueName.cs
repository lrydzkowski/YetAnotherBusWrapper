using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts and stops the host with CreateOnStartup and DeleteOnShutdown enabled and the invalid queue name '***'.
// Expect: Host start throws InvalidOperationException saying the queue name contains no letters or digits, although
// FailStartupOnProvisioningError is off, no queue exists, and no attempt to create or delete a queue is logged.
internal class T10UnresolvableQueueName : IProvisioningTestCase
{
    public int TestCaseId => 10;

    public string QueueLogicalName => "orders";

    public int? ExistingQueueMaxDeliveryCount => null;

    public bool QueueCreatedDuringProvisioning => false;

    public bool StartCancelledDuringProvisioning => false;

    public void ConfigureQueue(QueueOptions options)
    {
        options.QueueName = "***";
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }

    public void ConfigureCreateOptions(CreateQueueOptions options)
    {
    }
}
