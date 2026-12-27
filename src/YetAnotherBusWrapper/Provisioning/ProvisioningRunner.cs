using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Provisioning;

internal sealed partial class ProvisioningRunner
{
    private readonly ILogger _logger;
    private readonly EntityOptionsStore _optionsStore;

    public ProvisioningRunner(EntityOptionsStore optionsStore, ILogger logger)
    {
        _optionsStore = optionsStore;
        _logger = logger;
    }

    public async Task CreateAsync(IEnumerable<ProvisioningCandidate> candidates, CancellationToken cancellationToken)
    {
        foreach (ProvisioningCandidate candidate in candidates)
        {
            NamespaceOptions namespaceOptions = _optionsStore.GetNamespace(candidate.NamespaceName);
            if (!(candidate.CreateOnStartup ?? namespaceOptions.CreateOnStartup))
            {
                continue;
            }

            await CreateAsync(
                candidate.CreateEntity(),
                candidate.FailStartupOnProvisioningError ?? namespaceOptions.FailStartupOnProvisioningError,
                cancellationToken
            );
        }
    }

    public async Task DeleteAsync(IEnumerable<ProvisioningCandidate> candidates, CancellationToken cancellationToken)
    {
        foreach (ProvisioningCandidate candidate in candidates.Where(candidate => candidate.DeleteOnShutdown))
        {
            await DeleteAsync(candidate.CreateEntity(), cancellationToken);
        }
    }

    private async Task CreateAsync(
        IProvisionedEntity entity,
        bool failStartupOnError,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await CreateIfMissingAsync(entity, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogCreationFailed(_logger, exception, entity.Kind.ToLogName(), entity.LogicalEntityName, entity.EntityName);
            if (failStartupOnError)
            {
                throw;
            }
        }
    }

    private async Task DeleteAsync(IProvisionedEntity entity, CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            await entity.DeleteAsync(cancellationToken);
            LogDeleted(_logger, entity.Kind.ToLogName(), entity.LogicalEntityName, entity.EntityName);
        }
        catch (Exception exception)
        {
            LogDeletionFailed(_logger, exception, entity.Kind.ToLogName(), entity.LogicalEntityName, entity.EntityName);
        }
    }

    private async Task CreateIfMissingAsync(IProvisionedEntity entity, CancellationToken cancellationToken)
    {
        if (await entity.ExistsAsync(cancellationToken))
        {
            LogAlreadyExists(_logger, entity.Kind, entity.LogicalEntityName, entity.EntityName);

            return;
        }

        try
        {
            await entity.CreateAsync(cancellationToken);
        }
        catch (ServiceBusException exception)
            when (exception.Reason == ServiceBusFailureReason.MessagingEntityAlreadyExists)
        {
            LogAlreadyExists(_logger, entity.Kind, entity.LogicalEntityName, entity.EntityName);

            return;
        }

        LogCreated(_logger, entity.Kind.ToLogName(), entity.LogicalEntityName, entity.EntityName);
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Created {EntityKind} '{LogicalEntityName}' (entity name '{EntityName}')"
    )]
    private static partial void LogCreated(
        ILogger logger,
        string entityKind,
        string logicalEntityName,
        string entityName
    );

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "{EntityKind} '{LogicalEntityName}' already exists (entity name '{EntityName}')"
    )]
    private static partial void LogAlreadyExists(
        ILogger logger,
        EntityKind entityKind,
        string logicalEntityName,
        string entityName
    );

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Failed to create {EntityKind} '{LogicalEntityName}' (entity name '{EntityName}')"
    )]
    private static partial void LogCreationFailed(
        ILogger logger,
        Exception exception,
        string entityKind,
        string logicalEntityName,
        string entityName
    );

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Deleted {EntityKind} '{LogicalEntityName}' (entity name '{EntityName}')"
    )]
    private static partial void LogDeleted(
        ILogger logger,
        string entityKind,
        string logicalEntityName,
        string entityName
    );

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Failed to delete {EntityKind} '{LogicalEntityName}' (entity name '{EntityName}')"
    )]
    private static partial void LogDeletionFailed(
        ILogger logger,
        Exception exception,
        string entityKind,
        string logicalEntityName,
        string entityName
    );
}
