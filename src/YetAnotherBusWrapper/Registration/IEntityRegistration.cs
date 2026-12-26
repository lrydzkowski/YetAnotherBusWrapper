namespace YetAnotherBusWrapper.Registration;

internal interface IEntityRegistration
{
    Type MessageType { get; }

    string LogicalEntityName { get; }

    Func<string> GetNamespaceName { get; }
}
