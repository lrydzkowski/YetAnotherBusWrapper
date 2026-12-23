namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data;

public interface ISeveralEntitiesTestCase
{
    int TestCaseId { get; }
    IReadOnlyList<string> QueueLogicalNames { get; }
    IReadOnlyList<string> TopicLogicalNames { get; }
    string SubscriptionName { get; }
    IReadOnlyList<SenderMessage> Messages { get; }
    bool MessagesAreConsumed { get; }
    bool DisposeAsynchronously { get; }
    void RegisterConsumers(YetAnotherBusWrapperBuilder builder);
}
