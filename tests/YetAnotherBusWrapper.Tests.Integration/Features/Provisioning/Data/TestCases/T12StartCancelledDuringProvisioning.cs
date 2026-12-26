using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts the host with CreateOnStartup enabled and FailStartupOnProvisioningError unset, and cancels the start token
// while the create options are built.
// Expect: StartAsync throws a cancellation exception although provisioning errors don't fail startup, no queue is
// created, and no 'Failed to create queue' error log is written.
internal class T12StartCancelledDuringProvisioning : IProvisioningTestCase
{
    public int TestCaseId => 12;

    public string QueueLogicalName => "orders";

    public int? ExistingQueueMaxDeliveryCount => null;

    public bool QueueCreatedDuringProvisioning => false;

    public bool StartCancelledDuringProvisioning => true;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void ConfigureCreateOptions(CreateQueueOptions options)
    {
    }
}
