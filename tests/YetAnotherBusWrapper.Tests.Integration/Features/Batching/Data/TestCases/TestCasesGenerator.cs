namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IBatchingTestCase> Generate()
    {
        yield return new T01SmallCollection();
        yield return new T02CollectionLargerThanBatchLimit();
        yield return new T03OversizedMessageInCollection();
        yield return new T04OversizedSingleMessage();
        yield return new T05EmptyCollection();
        yield return new T06SkipFirstMessage();
        yield return new T07SkipMiddleMessage();
        yield return new T08SkipLastMessage();
        yield return new T09SkipSeveralMessagesBetweenBatches();
        yield return new T10SkipAllMessages();
        yield return new T11SkipSingleMessage();
        yield return new T12SkipOptionWithoutOversizedMessages();
        yield return new T13SendWithTokenOnly();
        yield return new T14CancelledSendWithTokenOnly();
    }
}
