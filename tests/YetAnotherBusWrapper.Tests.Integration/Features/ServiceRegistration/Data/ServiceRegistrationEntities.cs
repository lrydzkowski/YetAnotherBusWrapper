namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data;

public record ServiceRegistrationEntities(
    string ConnectionString,
    string AdministrationConnectionString,
    string QueueName,
    string TopicName
);
