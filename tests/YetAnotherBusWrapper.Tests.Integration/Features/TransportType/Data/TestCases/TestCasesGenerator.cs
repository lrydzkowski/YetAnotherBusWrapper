namespace YetAnotherBusWrapper.Tests.Integration.Features.TransportType.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<ITransportTypeTestCase> Generate()
    {
        yield return new T01SendToQueue();
        yield return new T02SendToTopic();
        yield return new T03ReceiveFromQueue();
        yield return new T04ReceiveFromSubscription();
        yield return new T05PeekQueue();
        yield return new T06PeekSubscription();
    }
}
