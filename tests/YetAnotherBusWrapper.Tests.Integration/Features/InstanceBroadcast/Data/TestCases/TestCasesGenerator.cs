namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceBroadcast.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IInstanceBroadcastTestCase> Generate()
    {
        yield return new T01TwoInstances();
        yield return new T02LongInstanceNames();
        yield return new T03OverlappingProcesses();
    }
}
