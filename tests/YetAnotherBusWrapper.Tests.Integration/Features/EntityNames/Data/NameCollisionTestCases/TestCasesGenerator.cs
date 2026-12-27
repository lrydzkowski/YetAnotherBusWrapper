namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IEntityNameCollisionsTestCase> Generate()
    {
        yield return new T01DefaultNames();
        yield return new T02ExplicitNames();
        yield return new T03ExplicitNamesInNamedNamespace();
        yield return new T04DifferentNamespaces();
        yield return new T05SharedLogicalNameWithDifferentEntityNames();
        yield return new T06DisabledQueue();
        yield return new T07DisabledTopic();
    }
}
