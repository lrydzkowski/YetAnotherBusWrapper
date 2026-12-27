using Azure.Messaging.ServiceBus.Administration;

namespace YetAnotherBusWrapper.Registration;

internal sealed record QueueRegistration(
    Type MessageType,
    string LogicalEntityName,
    Func<string> GetNamespaceName,
    Action<CreateQueueOptions> ConfigureCreateOptions
) : IEntityRegistration;
