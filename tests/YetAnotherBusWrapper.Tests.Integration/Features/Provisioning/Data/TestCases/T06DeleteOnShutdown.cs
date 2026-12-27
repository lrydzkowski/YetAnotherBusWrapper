using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts and stops the host with CreateOnStartup and DeleteOnShutdown enabled.
// Expect: The queue exists after start and is gone after stop, with 'Created queue' and 'Deleted queue' information
// logs.
internal class T06DeleteOnShutdown : IProvisioningTestCase
{
    public int TestCaseId => 6;

    public string QueueLogicalName => "orders";

    public int? ExistingQueueMaxDeliveryCount => null;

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
