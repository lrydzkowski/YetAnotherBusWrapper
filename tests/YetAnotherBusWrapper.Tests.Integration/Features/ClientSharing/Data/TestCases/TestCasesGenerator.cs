namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

internal static class TestCasesGenerator
{
    public static IEnumerable<IClientSharingTestCase> Generate()
    {
        yield return new T01DefaultRetryOptionsWithManyRegistrations();
        yield return new T02SameCustomRetryOptions();
        yield return new T03DifferentRetryOptions();
        yield return new T04DifferentRetryOptionsWithHostedServicesDisabled();
        yield return new T05DifferentRetryOptionsWithSharedAdministrationConnectionString();
        yield return new T06DifferentRetryOptionsWithSharedCredential();
        yield return new T07DifferentRetryOptionsWithSeparateCredentials();
        yield return new T08DifferentRetryOptionsWithSharedAdministrationCredential();
        yield return new T09DifferentTransportTypes();
        yield return new T10DifferentTransportTypesWithHostedServicesDisabled();
        yield return new T11DifferentTransportTypesWithSharedCredential();
        yield return new T12DifferentTransportTypesWithSharedAdministrationCredential();
        yield return new T13DifferentTransportTypeOfDisabledTopic();
        yield return new T14SameCustomTransportType();
        yield return new T15DifferentTransportTypesWithSharedAdministrationConnectionString();
    }
}
