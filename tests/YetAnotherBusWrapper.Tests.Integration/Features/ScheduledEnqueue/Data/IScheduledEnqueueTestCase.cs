using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ScheduledEnqueue.Data;

public interface IScheduledEnqueueTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    bool QueueExistsBeforeStart { get; }
    TimeSpan ScheduleDelay { get; }
    IReadOnlyList<OrderPlaced> Messages { get; }
}
