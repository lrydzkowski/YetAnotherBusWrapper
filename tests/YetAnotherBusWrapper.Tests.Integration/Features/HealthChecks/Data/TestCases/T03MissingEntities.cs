namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Runs the health checks with the default check kind when no queue, topic or subscription exists.
// Expect: The overall status is Unhealthy and each of the four entries reports that its entity doesn't exist, without
// an exception.
internal class T03MissingEntities : IHealthChecksTestCase
{
    public int TestCaseId => 3;

    public bool EntitiesExist => false;
}
