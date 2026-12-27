using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts and stops the host with CreateOnStartup enabled and MaxDeliveryCount 5 while another client creates the queue
// with default settings inside the create options callback.
// Expect: The provisioner treats the conflict as an existing queue: it logs 'already exists', the queue keeps the other
// client's MaxDeliveryCount 10 instead of 5, and the host starts and stops without throwing.
internal class T11QueueCreatedDuringProvisioning : IProvisioningTestCase
{
    public int TestCaseId => 11;

    public string QueueLogicalName => "orders";

    public int? ExistingQueueMaxDeliveryCount => null;

    public bool QueueCreatedDuringProvisioning => true;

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
