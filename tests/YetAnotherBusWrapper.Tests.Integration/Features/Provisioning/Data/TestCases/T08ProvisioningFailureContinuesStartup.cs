using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts and stops the host with CreateOnStartup enabled and a create options callback that throws, with
// FailStartupOnProvisioningError left unset.
// Expect: The host still starts and stops without throwing, no queue is created, and a 'Failed to create queue' error
// log is written.
internal class T08ProvisioningFailureContinuesStartup : IProvisioningTestCase
{
    public int TestCaseId => 8;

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
        throw new InvalidOperationException("Create options rejected.");
    }
}
