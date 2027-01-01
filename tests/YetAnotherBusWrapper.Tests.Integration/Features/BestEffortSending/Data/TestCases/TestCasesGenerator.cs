namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IBestEffortSendingTestCase> Generate()
    {
        yield return new T01EnabledQueue();
        yield return new T02DisabledQueue();
        yield return new T03DisabledTopic();
        yield return new T04MissingQueue();
        yield return new T05OversizedMessageAfterFirstBatch();
        yield return new T06CancelledSendToBestEffortQueue();
        yield return new T07MissingTopic();
        yield return new T08SkipOversizedMessage();
        yield return new T09FailedSendAfterSkippedMessage();
        yield return new T10ConfigureMessageThrows();
        yield return new T11SerializerThrows();
        yield return new T12SerializerTimesOut();
    }
}
