using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.NullMessages.Data.TestCases;

// Sends null as a single message to an enabled queue.
// Expect: SendAsync throws ArgumentNullException for the message parameter, the queue stays empty, and no send is
// logged.
internal class T01SingleNullMessage : INullMessagesTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsCollection => false;

    public IReadOnlyList<OrderPlaced> Messages => [null!];

    public void ConfigureQueue(QueueOptions options)
    {
    }
}
