using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.NullMessages.Data;

public interface INullMessagesTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    bool QueueExistsBeforeStart { get; }
    bool SendAsCollection { get; }
    IReadOnlyList<OrderPlaced> Messages { get; }
    void ConfigureQueue(QueueOptions options);
}
