namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Registers only AddHealthChecks().AddYetAnotherBusWrapper() without calling AddYetAnotherBusWrapper on the service
// collection, then runs the health checks.
// Expect: Resolving the health check service throws InvalidOperationException saying the health checks require
// AddYetAnotherBusWrapper, and no entries are reported.
internal class T08HealthChecksWithoutBusRegistration : IHealthChecksTestCase
{
    public int TestCaseId => 8;

    public bool EntitiesExist => false;

    public bool RegistersBus => false;
}
