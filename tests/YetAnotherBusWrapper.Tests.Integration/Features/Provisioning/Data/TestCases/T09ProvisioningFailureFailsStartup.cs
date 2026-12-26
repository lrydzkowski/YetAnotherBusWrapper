using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts the host with CreateOnStartup and FailStartupOnProvisioningError enabled and a create options callback that
// throws.
// Expect: StartAsync throws InvalidOperationException 'Create options rejected.', the host never starts or stops, no
// queue is created, and a 'Failed to create queue' error log is written.
internal class T09ProvisioningFailureFailsStartup : IProvisioningTestCase
{
    public int TestCaseId => 9;

    public string QueueLogicalName => "orders";

    public int? ExistingQueueMaxDeliveryCount => null;

    public bool QueueCreatedDuringProvisioning => false;

    public bool StartCancelledDuringProvisioning => false;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = true;
    }

    public void ConfigureCreateOptions(CreateQueueOptions options)
    {
        throw new InvalidOperationException("Create options rejected.");
    }
}
