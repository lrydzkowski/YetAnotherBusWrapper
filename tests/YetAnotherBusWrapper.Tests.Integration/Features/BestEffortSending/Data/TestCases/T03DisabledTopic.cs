using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

// Sends one order to a best-effort topic that is disabled and has an empty connection string.
// Expect: SendAsync returns Skipped without throwing and an Information log says sending to the disabled topic 'orders'
// was skipped.
internal class T03DisabledTopic : IBestEffortSendingTestCase
{
    public int TestCaseId => 3;

    public IReadOnlyList<OrderPlaced> TopicMessages => [new("order-001", 2, OrderStatus.New)];

    public void ConfigureTopic(TopicOptions options)
    {
        options.Enabled = false;
        options.ConnectionString = "";
    }
}
