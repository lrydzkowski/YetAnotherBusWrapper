namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data;

public record ExistingSubscription(string TopicLogicalName, string Name, bool RequiresSession);
