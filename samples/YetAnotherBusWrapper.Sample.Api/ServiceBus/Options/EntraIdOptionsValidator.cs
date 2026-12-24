using Microsoft.Extensions.Options;

namespace YetAnotherBusWrapper.Sample.Api.ServiceBus.Options;

internal sealed class EntraIdOptionsValidator : IValidateOptions<EntraIdOptions>
{
    public ValidateOptionsResult Validate(string? name, EntraIdOptions options)
    {
        string[] errors = [.. GetRequiredSettingErrors(options), .. GetAdministrationErrors(options)];

        return errors.Length == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }

    private static IEnumerable<string> GetRequiredSettingErrors(EntraIdOptions options)
    {
        string[] missingSettings = [.. GetMissingRequiredSettings(options)];
        if (missingSettings.Length == 0)
        {
            yield break;
        }

        yield return $"Queue '{LogicalEntityNames.Queues.Invoices}' requires these missing settings: "
            + $"{string.Join(", ", missingSettings)}. Set them, or set {EntraIdOptions.Position}:Invoices:Enabled to "
            + "false.";
    }

    private static IEnumerable<string> GetAdministrationErrors(EntraIdOptions options)
    {
        bool isClientIdMissing = string.IsNullOrWhiteSpace(options.AdministrationClientId);
        bool isClientSecretMissing = string.IsNullOrWhiteSpace(options.AdministrationClientSecret);
        if (isClientIdMissing == isClientSecretMissing)
        {
            yield break;
        }

        (string missingSetting, string presentSetting) = isClientIdMissing
            ? (nameof(EntraIdOptions.AdministrationClientId), nameof(EntraIdOptions.AdministrationClientSecret))
            : (nameof(EntraIdOptions.AdministrationClientSecret), nameof(EntraIdOptions.AdministrationClientId));

        yield return $"Queue '{LogicalEntityNames.Queues.Invoices}' requires "
            + $"{EntraIdOptions.Position}:{missingSetting} when {EntraIdOptions.Position}:{presentSetting} is set. "
            + "Set both, or leave both empty to use the runtime identity for administration.";
    }

    private static IEnumerable<string> GetMissingRequiredSettings(EntraIdOptions options)
    {
        (string Name, string? Value)[] requiredSettings =
        [
            (nameof(EntraIdOptions.FullyQualifiedNamespace), options.FullyQualifiedNamespace),
            (nameof(EntraIdOptions.TenantId), options.TenantId),
            (nameof(EntraIdOptions.ClientId), options.ClientId),
            (nameof(EntraIdOptions.ClientSecret), options.ClientSecret)
        ];

        return requiredSettings
            .Where(setting => string.IsNullOrWhiteSpace(setting.Value))
            .Select(setting => $"{EntraIdOptions.Position}:{setting.Name}");
    }
}
