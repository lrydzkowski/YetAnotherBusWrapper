using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.TestCases;

// Starts and stops the host with CreateOnStartup enabled, MaxDeliveryCount 4, and a 2 minute DuplicateDetectionWindow.
// Expect: The queue is created with MaxDeliveryCount 4, duplicate detection enabled, and a 2 minute history window,
// still exists after stop, and a 'Created queue' information log is written.
internal class T04MaxDeliveryCountAndDuplicateDetection : IProvisioningTestCase
{
    public int TestCaseId => 4;

    public string QueueLogicalName => "orders";

    public int? ExistingQueueMaxDeliveryCount => null;

    public bool QueueCreatedDuringProvisioning => false;

    public bool StartCancelledDuringProvisioning => false;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.MaxDeliveryCount = 4;
        options.DuplicateDetectionWindow = TimeSpan.FromMinutes(2);
    }

    public void ConfigureCreateOptions(CreateQueueOptions options)
    {
    }
}
