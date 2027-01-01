using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Provisioning;

internal sealed partial class ProvisioningRunner
{
    private readonly EntityNameResolver _entityNameResolver;
    private readonly ILogger _logger;
    private readonly EntityOptionsStore _optionsStore;

    public ProvisioningRunner(EntityOptionsStore optionsStore, EntityNameResolver entityNameResolver, ILogger logger)
    {
        _optionsStore = optionsStore;
        _entityNameResolver = entityNameResolver;
        _logger = logger;
    }

    public async Task CreateAsync(IEnumerable<ProvisioningCandidate> candidates, CancellationToken cancellationToken)
    {
        foreach (ProvisioningCandidate candidate in candidates)
        {
            NamespaceOptions namespaceOptions = _optionsStore.GetNamespace(candidate.NamespaceName);
            bool nameIsUniquePerProcess =
                candidate.UseInstanceSuffix && _entityNameResolver.InstanceSuffixIsUniquePerProcess;
            if (!(candidate.CreateOnStartup ?? namespaceOptions.CreateOnStartup))
            {
                if (nameIsUniquePerProcess)
                {
                    LogCannotExistInAdvance(candidate.CreateEntity());
                }

                continue;
            }

            await CreateAsync(
                candidate.CreateEntity(),
                candidate.FailStartupOnProvisioningError ?? namespaceOptions.FailStartupOnProvisioningError,
                nameIsUniquePerProcess,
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

    private void LogCannotExistInAdvance(IProvisionedEntity entity)
    {
        LogCannotExistInAdvance(_logger, entity.Kind, entity.LogicalEntityName, entity.EntityName);
    }

    private async Task CreateAsync(
        IProvisionedEntity entity,
        bool failStartupOnError,
        bool nameIsUniquePerProcess,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await CreateIfMissingAsync(entity, nameIsUniquePerProcess, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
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
            string entityKind = entity.Kind.ToLogName();
            LogDeleted(_logger, entityKind, entity.LogicalEntityName, entity.EntityName);
        }
        catch (Exception exception)
        {
            LogDeletionFailed(_logger, exception, entity.Kind.ToLogName(), entity.LogicalEntityName, entity.EntityName);
        }
    }

    private async Task CreateIfMissingAsync(
        IProvisionedEntity entity,
        bool nameIsUniquePerProcess,
        CancellationToken cancellationToken
    )
    {
        if (await entity.ExistsAsync(cancellationToken))
        {
            LogAlreadyExists(_logger, entity.Kind, entity.LogicalEntityName, entity.EntityName);

            return;
        }

        TimeSpan autoDeleteOnIdle;
        try
        {
            autoDeleteOnIdle = await entity.CreateAndGetAutoDeleteOnIdleAsync(cancellationToken);
        }
        catch (ServiceBusException exception)
            when (exception.Reason == ServiceBusFailureReason.MessagingEntityAlreadyExists)
        {
            LogAlreadyExists(_logger, entity.Kind, entity.LogicalEntityName, entity.EntityName);

            return;
        }

        string entityKind = entity.Kind.ToLogName();
        LogCreated(_logger, entityKind, entity.LogicalEntityName, entity.EntityName);
        if (nameIsUniquePerProcess && autoDeleteOnIdle == TimeSpan.MaxValue)
        {
            LogAutoDeleteOnIdleMissing(_logger, entity.Kind, entity.LogicalEntityName, entity.EntityName);
        }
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
        Level = LogLevel.Warning,
        Message =
            "{EntityKind} '{LogicalEntityName}' (entity name '{EntityName}') has an instance suffix that is unique to "
            + "this process but no AutoDeleteOnIdle, so it stays in the namespace if the process stops without "
            + "deleting it. Set AutoDeleteOnIdle with ConfigureCreateOptions."
    )]
    private static partial void LogAutoDeleteOnIdleMissing(
        ILogger logger,
        EntityKind entityKind,
        string logicalEntityName,
        string entityName
    );

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message =
            "{EntityKind} '{LogicalEntityName}' (entity name '{EntityName}') isn't created on startup and can't exist "
            + "in advance, because its instance suffix is unique to this process. Set CreateOnStartup, or use "
            + "EnvironmentInstanceNameProvider to keep the same name across restarts."
    )]
    private static partial void LogCannotExistInAdvance(
        ILogger logger,
        EntityKind entityKind,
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
