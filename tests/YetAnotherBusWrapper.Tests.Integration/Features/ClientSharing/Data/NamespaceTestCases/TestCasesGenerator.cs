namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.NamespaceTestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<INamespaceClientSharingTestCase> Generate()
    {
        yield return new T01DefaultRetryOptionsWithManyRegistrations();
        yield return new T02CustomRetryOptions();
        yield return new T07DifferentRetryOptionsWithSeparateCredentials();
        yield return new T12DifferentTransportTypesWithSharedAdministrationCredential();
        yield return new T13DifferentTransportTypeOfDisabledTopic();
        yield return new T14CustomTransportType();
        yield return new T15DifferentTransportTypesWithSharedAdministrationConnectionString();
        yield return new T16SameConnectionStringWithDifferentClientOptions();
    }
}
