using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts and stops the host with DeleteOnShutdown enabled but CreateOnStartup unset, so the queue never exists.
// Expect: The host starts and stops without throwing, no queue exists, and a 'Failed to delete queue' error log is
// written.
internal class T07DeletionFailure : IProvisioningTestCase
{
    public int TestCaseId => 7;

    public string QueueLogicalName => "orders";

    public int? ExistingQueueMaxDeliveryCount => null;

    public bool QueueCreatedDuringProvisioning => false;

    public bool StartCancelledDuringProvisioning => false;

    public void ConfigureQueue(QueueOptions options)
    {
        options.DeleteOnShutdown = true;
    }

    public void ConfigureCreateOptions(CreateQueueOptions options)
    {
    }
}
