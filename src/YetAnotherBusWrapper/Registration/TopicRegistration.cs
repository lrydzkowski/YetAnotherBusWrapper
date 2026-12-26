using Azure.Messaging.ServiceBus.Administration;

namespace YetAnotherBusWrapper.Registration;

internal sealed record TopicRegistration(
    Type MessageType,
    string LogicalEntityName,
    Func<string> GetNamespaceName,
    Action<CreateTopicOptions> ConfigureCreateOptions
) : IEntityRegistration;
