using Azure.Core;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Naming;

namespace YetAnotherBusWrapper.Options;

internal static class OptionValueRules
{
    private const int MaxClientRetries = 100;

    private static readonly TimeSpan MaxDuplicateDetectionWindow = TimeSpan.FromDays(7);
    private static readonly TimeSpan MaxShutdownTimeout = TimeSpan.FromDays(1);
    private static readonly TimeSpan MaxTryTimeout = TimeSpan.FromHours(1);
    private static readonly TimeSpan MinDuplicateDetectionWindow = TimeSpan.FromSeconds(20);

    public static ValidateOptionsResult ToValidationResult(IReadOnlyCollection<string> failures)
    {
        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    public static IEnumerable<string> GetAuthenticationFailures(
        string source,
        string? connectionString,
        string? fullyQualifiedNamespace,
        TokenCredential? credential
    )
    {
        bool hasConnectionString = !string.IsNullOrWhiteSpace(connectionString);
        bool hasNamespace = !string.IsNullOrWhiteSpace(fullyQualifiedNamespace);
        if (!hasConnectionString && !hasNamespace)
        {
            yield return credential is null
                ? $"{source} requires ConnectionString, or FullyQualifiedNamespace with Credential."
                : $"{source} requires FullyQualifiedNamespace when Credential is set.";
        }

        if (hasConnectionString && hasNamespace)
        {
            yield return $"{source} sets both ConnectionString and FullyQualifiedNamespace, but only one of them can "
                + "be set.";
        }

        if (hasConnectionString && credential is not null)
        {
            yield return $"{source} sets Credential, which can't be used with ConnectionString.";
        }

        if (hasNamespace && credential is null)
        {
            yield return $"{source} requires Credential when FullyQualifiedNamespace is set.";
        }

        if (hasNamespace && (fullyQualifiedNamespace!.Contains("://") || fullyQualifiedNamespace.Contains(';')))
        {
            yield return $"{source} has a FullyQualifiedNamespace that isn't a host name. A host name such as "
                + "example.servicebus.windows.net is expected, not a URI or a connection string.";
        }
    }

    public static IEnumerable<string> GetAdministrationAuthenticationFailures(
        string source,
        string? fullyQualifiedNamespace,
        string? administrationConnectionString,
        TokenCredential? administrationCredential
    )
    {
        if (administrationCredential is null)
        {
            yield break;
        }

        if (string.IsNullOrWhiteSpace(fullyQualifiedNamespace))
        {
            yield return $"{source} requires FullyQualifiedNamespace when AdministrationCredential is set.";
        }

        if (!string.IsNullOrWhiteSpace(administrationConnectionString))
        {
            yield return $"{source} sets both AdministrationConnectionString and AdministrationCredential, but only "
                + "one of them can be set.";
        }
    }

    public static IEnumerable<string> GetEntityNameFailures(
        EntityKind kind,
        string entity,
        string optionName,
        string? configuredName,
        string? logicalName
    )
    {
        if (configuredName is null)
        {
            return GetDefaultEntityNameFailures(kind, entity, optionName, logicalName);
        }

        if (string.IsNullOrWhiteSpace(configuredName))
        {
            return [$"{entity} has a blank {optionName}, which must be a name or left unset."];
        }

        return EntityNameRules.GetBrokenRules(kind, configuredName)
            .Select(rule => $"{entity} has {optionName} '{configuredName}', which {rule}.");
    }

    public static IEnumerable<string> GetMaxDeliveryCountFailures(string entity, int maxDeliveryCount)
    {
        if (maxDeliveryCount < 1)
        {
            yield return $"{entity} has MaxDeliveryCount {maxDeliveryCount}, which must be at least 1.";
        }
    }

    public static IEnumerable<string> GetDuplicateDetectionWindowFailures(
        string entity,
        TimeSpan duplicateDetectionWindow
    )
    {
        if (duplicateDetectionWindow == TimeSpan.Zero)
        {
            yield break;
        }

        if (duplicateDetectionWindow < MinDuplicateDetectionWindow
            || duplicateDetectionWindow > MaxDuplicateDetectionWindow)
        {
            yield return $"{entity} has DuplicateDetectionWindow {duplicateDetectionWindow}, which must be zero or "
                + $"between {MinDuplicateDetectionWindow} and {MaxDuplicateDetectionWindow}.";
        }
    }

    public static IEnumerable<string> GetTransportTypeFailures(string source, ServiceBusTransportType transportType)
    {
        if (!Enum.IsDefined(transportType))
        {
            yield return $"{source} has TransportType {transportType}, which must be one of: "
                + $"{string.Join(", ", Enum.GetNames<ServiceBusTransportType>())}.";
        }
    }

    public static IEnumerable<string> GetClientRetryFailures(string source, ClientRetryOptions? clientRetry)
    {
        if (clientRetry is null)
        {
            yield return $"{source} requires ClientRetry.";

            yield break;
        }

        if (clientRetry.MaxRetries is < 0 or > MaxClientRetries)
        {
            yield return $"{source} has ClientRetry.MaxRetries {clientRetry.MaxRetries}, which must be between 0 and "
                + $"{MaxClientRetries}.";
        }

        if (clientRetry.TryTimeout < TimeSpan.Zero || clientRetry.TryTimeout > MaxTryTimeout)
        {
            yield return $"{source} has ClientRetry.TryTimeout {clientRetry.TryTimeout}, which must be between "
                + $"{TimeSpan.Zero} and {MaxTryTimeout}.";
        }

        if (clientRetry.MaxDelay < TimeSpan.Zero)
        {
            yield return $"{source} has ClientRetry.MaxDelay {clientRetry.MaxDelay}, which must not be negative.";
        }
    }

    public static IEnumerable<string> GetShutdownTimeoutFailures(string optionName, TimeSpan timeout)
    {
        if (timeout == Timeout.InfiniteTimeSpan)
        {
            yield break;
        }

        if (timeout <= TimeSpan.Zero || timeout > MaxShutdownTimeout)
        {
            yield return $"Shutdown has {optionName} {timeout}, which must be greater than zero and at most "
                + $"{MaxShutdownTimeout}, or Timeout.InfiniteTimeSpan.";
        }
    }

    public static IEnumerable<string> GetConsumerProcessingFailures(string entity, IConsumerProcessingOptions options)
    {
        if (options.MaxConcurrentCalls < 1)
        {
            yield return $"{entity} has MaxConcurrentCalls {options.MaxConcurrentCalls}, which must be at least 1.";
        }

        if (options.PrefetchCount < 0)
        {
            yield return $"{entity} has PrefetchCount {options.PrefetchCount}, which must not be negative.";
        }

        if (options.MaxAutoLockRenewalDuration < TimeSpan.Zero
            && options.MaxAutoLockRenewalDuration != Timeout.InfiniteTimeSpan)
        {
            yield return $"{entity} has MaxAutoLockRenewalDuration {options.MaxAutoLockRenewalDuration}, which must "
                + "not be negative, except for Timeout.InfiniteTimeSpan.";
        }

        if (options.MaxConcurrentSessions < 1)
        {
            yield return $"{entity} has MaxConcurrentSessions {options.MaxConcurrentSessions}, which must be at "
                + "least 1.";
        }

        if (options.SessionIdleTimeout <= TimeSpan.Zero)
        {
            yield return $"{entity} has SessionIdleTimeout {options.SessionIdleTimeout}, which must be greater than "
                + "zero.";
        }
    }

    private static IEnumerable<string> GetDefaultEntityNameFailures(
        EntityKind kind,
        string entity,
        string optionName,
        string? logicalName
    )
    {
        if (string.IsNullOrEmpty(logicalName))
        {
            return [];
        }

        return EntityNameRules.GetBrokenRules(kind, logicalName)
            .Select(
                rule => $"{entity} uses its logical name '{logicalName}' as the entity name, which {rule}. Set "
                    + $"{optionName} to use a different name."
            );
    }
}
