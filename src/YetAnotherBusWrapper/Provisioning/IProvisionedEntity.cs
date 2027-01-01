using YetAnotherBusWrapper.Naming;

namespace YetAnotherBusWrapper.Provisioning;

internal interface IProvisionedEntity
{
    EntityKind Kind { get; }

    string LogicalEntityName { get; }

    string EntityName { get; }

    Task<bool> ExistsAsync(CancellationToken cancellationToken);

    Task<TimeSpan> CreateAndGetAutoDeleteOnIdleAsync(CancellationToken cancellationToken);

    Task DeleteAsync(CancellationToken cancellationToken);
}
