using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts and stops the host with CreateOnStartup and DeleteOnShutdown enabled and the invalid queue name '***'.
// Expect: The host starts and stops without throwing, no queue exists, and 'Failed to create queue' and 'Failed to
// delete queue' error logs are written for entity name '***'.
internal class T10UnresolvableQueueName : IProvisioningTestCase
{
    public int TestCaseId => 10;

    public string QueueLogicalName => "orders";

    public int? ExistingQueueMaxDeliveryCount => null;

    public bool QueueCreatedDuringProvisioning => false;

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
