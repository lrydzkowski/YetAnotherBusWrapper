namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Creates the queue, topic and both subscriptions beforehand and runs the health checks with the default check kind.
// Expect: The overall status is Healthy and each of the four entries reports that its entity exists.
internal class T01ExistingEntities : IHealthChecksTestCase
{
    public int TestCaseId => 1;
}
