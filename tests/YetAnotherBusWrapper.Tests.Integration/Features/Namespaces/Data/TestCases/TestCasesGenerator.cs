namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<INamespacesTestCase> Generate()
    {
        yield return new T01SeveralEntitiesInDefaultNamespace();
        yield return new T02OneMessageTypeInTwoNamespaces();
        yield return new T03SameConnectionUnderTwoNames();
        yield return new T04DifferentTransportTypes();
        yield return new T05UnregisteredNamespaceWithHostedServicesDisabled();
        yield return new T07ConnectionChangedAfterStart();
        yield return new T08UnregisteredDefaultNamespaceWithHostedServicesDisabled();
        yield return new T09NamespaceSetAfterSubscription();
    }
}
