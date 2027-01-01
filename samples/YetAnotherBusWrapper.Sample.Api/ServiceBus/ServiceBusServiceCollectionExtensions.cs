using System.Text.Json;
using System.Text.Json.Serialization;
using Azure.Core;
using Azure.Identity;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Sample.Api.Features.Audit;
using YetAnotherBusWrapper.Sample.Api.Features.Invoices;
using YetAnotherBusWrapper.Sample.Api.Features.Notifications;
using YetAnotherBusWrapper.Sample.Api.Features.Orders;
using YetAnotherBusWrapper.Sample.Api.Features.Payments;
using YetAnotherBusWrapper.Sample.Api.Features.Prices;
using YetAnotherBusWrapper.Sample.Api.Features.Reports;
using YetAnotherBusWrapper.Sample.Api.Features.Shipments;
using YetAnotherBusWrapper.Sample.Api.Features.Stock;
using YetAnotherBusWrapper.Sample.Api.ServiceBus.Options;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Sample.Api.ServiceBus;

internal static class ServiceBusServiceCollectionExtensions
{
    private const string ServiceBusSectionName = "ServiceBus";

    private const string AuditQueueNameVariable = "SAMPLE_AUDIT_QUEUE_NAME";

    private const string AdministrationCredentialKey = "administration";

    public static IServiceCollection AddSampleServiceBus(this IServiceCollection services, IConfiguration configuration)
    {
        return services.AddOptions(configuration).AddServices().AddBus(configuration);
    }

    private static IServiceCollection AddOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<EntraIdOptions>().Bind(configuration.GetSection(EntraIdOptions.Position));
        services.AddSingleton<IValidateOptions<EntraIdOptions>, EntraIdOptionsValidator>();

        return services;
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<IOrderNotifier, ServiceBusOrderNotifier>();
        services.AddSingleton<TokenCredential>(CreateEntraIdCredential);
        services.AddKeyedSingleton<TokenCredential>(
            AdministrationCredentialKey,
            (serviceProvider, _) => CreateAdministrationEntraIdCredential(serviceProvider)
        );

        return services;
    }

    private static ClientSecretCredential CreateEntraIdCredential(IServiceProvider serviceProvider)
    {
        EntraIdOptions options = serviceProvider.GetRequiredService<IOptions<EntraIdOptions>>().Value;

        return new ClientSecretCredential(options.TenantId, options.ClientId, options.ClientSecret);
    }

    private static ClientSecretCredential CreateAdministrationEntraIdCredential(IServiceProvider serviceProvider)
    {
        EntraIdOptions options = serviceProvider.GetRequiredService<IOptions<EntraIdOptions>>().Value;

        return new ClientSecretCredential(
            options.TenantId,
            options.AdministrationClientId,
            options.AdministrationClientSecret
        );
    }

    private static IServiceCollection AddBus(this IServiceCollection services, IConfiguration configuration)
    {
        SampleOptions sampleOptions = configuration.GetSection(SampleOptions.Position).Get<SampleOptions>()
            ?? new SampleOptions();
        IConfigurationSection serviceBus = configuration.GetSection(ServiceBusSectionName);
        IConfigurationSection serviceBusEntraId = configuration.GetSection(EntraIdOptions.Position);

        return services.AddYetAnotherBusWrapper(
            busBuilder =>
            {
                busBuilder.ConfigureSerialization(sampleOptions);
                busBuilder.ConfigureInstanceName(sampleOptions);
                busBuilder.ConfigureHostedServices(sampleOptions);
                busBuilder.AddNamespaces(serviceBus, serviceBusEntraId);
                busBuilder.AddOrders(serviceBus);
                busBuilder.AddPayments(serviceBus);
                busBuilder.AddShipments(serviceBus);
                busBuilder.AddReports(serviceBus);
                busBuilder.AddAudit(serviceBus);
                busBuilder.AddStock(serviceBus);
                busBuilder.AddInvoices(serviceBusEntraId);
                busBuilder.AddPrices(serviceBus);
                busBuilder.AddCacheInvalidation(serviceBus);
                busBuilder.AddNotifications(serviceBus);
            }
        );
    }

    private static void ConfigureSerialization(this YetAnotherBusWrapperBuilder busBuilder, SampleOptions sampleOptions)
    {
        busBuilder.ConfigureJsonSerializerOptions(
            options => options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        );
        if (sampleOptions.UseCustomMessageSerializer)
        {
            busBuilder.UseMessageSerializer<MessageTypeJsonSerializer>();
        }
    }

    private static void ConfigureInstanceName(this YetAnotherBusWrapperBuilder busBuilder, SampleOptions sampleOptions)
    {
        if (!string.IsNullOrWhiteSpace(sampleOptions.InstanceName))
        {
            busBuilder.UseInstanceNameProvider(new ConfiguredInstanceNameProvider(sampleOptions.InstanceName));
        }
    }

    private static void ConfigureHostedServices(
        this YetAnotherBusWrapperBuilder busBuilder,
        SampleOptions sampleOptions
    )
    {
        if (sampleOptions.DisableHostedServices)
        {
            busBuilder.DisableHostedServices();
        }
    }

    private static void AddNamespaces(
        this YetAnotherBusWrapperBuilder busBuilder,
        IConfigurationSection serviceBus,
        IConfigurationSection serviceBusEntraId
    )
    {
        busBuilder.AddNamespace().Bind(serviceBus);
        busBuilder.AddNamespace(EntraIdOptions.NamespaceName)
            .Bind(serviceBusEntraId)
            .Configure<IServiceProvider>(
                (options, serviceProvider) => SetEntraIdCredentials(options, serviceProvider, serviceBusEntraId)
            );
    }

    private static void SetEntraIdCredentials(
        NamespaceOptions options,
        IServiceProvider serviceProvider,
        IConfigurationSection serviceBusEntraId
    )
    {
        bool isInvoicesQueueEnabled = serviceBusEntraId.GetValue("Invoices:Enabled", true);
        if (!isInvoicesQueueEnabled)
        {
            return;
        }

        options.Credential = serviceProvider.GetRequiredService<TokenCredential>();
        if (serviceProvider.GetRequiredService<IOptions<EntraIdOptions>>().Value.HasAdministrationIdentity)
        {
            options.AdministrationCredential =
                serviceProvider.GetRequiredKeyedService<TokenCredential>(AdministrationCredentialKey);
        }
    }

    private static void AddOrders(this YetAnotherBusWrapperBuilder busBuilder, IConfigurationSection serviceBus)
    {
        busBuilder.AddQueue<OrderPlaced>(
            LogicalEntityNames.Queues.Orders,
            queue =>
            {
                queue.Options.Bind(serviceBus.GetSection("Orders"));
                queue.ConfigureMessage(
                    (serviceBusMessage, message) => serviceBusMessage.CorrelationId = message.OrderId
                );
                queue.ConfigureCreateOptions(
                    options =>
                    {
                        options.LockDuration = TimeSpan.FromMinutes(1);
                        options.DefaultMessageTimeToLive = TimeSpan.FromDays(7);
                    }
                );
                queue.AddConsumer<OrderPlacedConsumer>().Bind(serviceBus.GetSection("Orders:Consumer"));
            }
        );
    }

    private static void AddPayments(this YetAnotherBusWrapperBuilder busBuilder, IConfigurationSection serviceBus)
    {
        busBuilder.AddQueue<PaymentRequested>(
            LogicalEntityNames.Queues.Payments,
            queue =>
            {
                queue.Options.Bind(serviceBus.GetSection("Payments"));
                queue.AddConsumer<PaymentRequestedConsumer>().Bind(serviceBus.GetSection("Payments:Consumer"));
            }
        );
    }

    private static void AddShipments(this YetAnotherBusWrapperBuilder busBuilder, IConfigurationSection serviceBus)
    {
        busBuilder.AddQueue<ShipmentStatusChanged>(
            LogicalEntityNames.Queues.Shipments,
            queue =>
            {
                queue.Options.Bind(serviceBus.GetSection("Shipments"));
                queue.ConfigureMessage(
                    (serviceBusMessage, message) => serviceBusMessage.SessionId = message.ShipmentId
                );
                queue.AddConsumer<ShipmentStatusChangedConsumer>().Bind(serviceBus.GetSection("Shipments:Consumer"));
            }
        );
    }

    private static void AddReports(this YetAnotherBusWrapperBuilder busBuilder, IConfigurationSection serviceBus)
    {
        busBuilder.AddQueue<ReportRequested>(
            LogicalEntityNames.Queues.Reports,
            queue =>
            {
                queue.Options.Bind(serviceBus.GetSection("Reports"));
                queue.AddConsumer<ReportRequestedConsumer>().Bind(serviceBus.GetSection("Reports:Consumer"));
            }
        );
    }

    private static void AddAudit(this YetAnotherBusWrapperBuilder busBuilder, IConfigurationSection serviceBus)
    {
        busBuilder.AddQueue<AuditEntryRecorded>(
            LogicalEntityNames.Queues.Audit,
            queue => queue.Options
                .Bind(serviceBus.GetSection("Audit"))
                .PostConfigure(
                    options => options.QueueName =
                        Environment.GetEnvironmentVariable(AuditQueueNameVariable) ?? options.QueueName
                )
        );
    }

    private static void AddStock(this YetAnotherBusWrapperBuilder busBuilder, IConfigurationSection serviceBus)
    {
        busBuilder.AddQueue<StockChanged>(
            LogicalEntityNames.Queues.StockEu,
            queue =>
            {
                queue.Options.Bind(serviceBus.GetSection("Stock:Eu"));
                queue.AddConsumer<StockChangedConsumer>().Bind(serviceBus.GetSection("Stock:Eu:Consumer"));
            }
        );
        busBuilder.AddQueue<StockChanged>(
            LogicalEntityNames.Queues.StockUs,
            queue =>
            {
                queue.Options
                    .Bind(serviceBus.GetSection("Stock:Us"))
                    .Configure(options => options.MessageSerializer = CreateIntegerEnumSerializer());
                queue.AddConsumer<StockChangedConsumer>().Bind(serviceBus.GetSection("Stock:Us:Consumer"));
            }
        );
    }

    private static JsonMessageSerializer CreateIntegerEnumSerializer()
    {
        JsonSerializerOptions integerEnumOptions = JsonMessageSerializer.CreateDefaultOptions();
        integerEnumOptions.Converters.Clear();

        return new JsonMessageSerializer(integerEnumOptions);
    }

    private static void AddInvoices(
        this YetAnotherBusWrapperBuilder busBuilder,
        IConfigurationSection serviceBusEntraId
    )
    {
        busBuilder.AddQueue<InvoiceIssued>(
            LogicalEntityNames.Queues.Invoices,
            queue =>
            {
                queue.UseNamespace(EntraIdOptions.NamespaceName);
                queue.Options.Bind(serviceBusEntraId.GetSection("Invoices"));
                queue.AddConsumer<InvoiceIssuedConsumer>().Bind(serviceBusEntraId.GetSection("Invoices:Consumer"));
            }
        );
    }

    private static void AddPrices(this YetAnotherBusWrapperBuilder busBuilder, IConfigurationSection serviceBus)
    {
        busBuilder.AddTopic<PriceChanged>(
            LogicalEntityNames.Topics.Prices,
            topic =>
            {
                topic.Options.Bind(serviceBus.GetSection("Prices"));
                topic.ConfigureMessage(
                    (serviceBusMessage, message) =>
                    {
                        serviceBusMessage.MessageId = MessageIdBuilder.FromContent(
                            $"{message.ProductId}-{message.Price}"
                        );
                        serviceBusMessage.ApplicationProperties["productId"] = message.ProductId;
                    }
                );
                topic.AddSubscription<PriceCacheConsumer>(
                    LogicalEntityNames.Subscriptions.PriceCache,
                    subscription =>
                    {
                        subscription.Options.Bind(serviceBus.GetSection("Prices:Cache"));
                        subscription.ConfigureCreateOptions(
                            options => options.DeadLetteringOnMessageExpiration = true
                        );
                    }
                );
                topic.AddSubscription<PriceSearchIndexConsumer>(
                    LogicalEntityNames.Subscriptions.PriceSearch,
                    subscription => subscription.Options.Bind(serviceBus.GetSection("Prices:Search"))
                );
            }
        );
    }

    private static void AddCacheInvalidation(
        this YetAnotherBusWrapperBuilder busBuilder,
        IConfigurationSection serviceBus
    )
    {
        busBuilder.AddTopic<CacheInvalidated>(
            LogicalEntityNames.Topics.CacheInvalidation,
            topic =>
            {
                topic.Options.Bind(serviceBus.GetSection("CacheInvalidation"));
                topic.AddSubscription<CacheInvalidatedConsumer>(
                    LogicalEntityNames.Subscriptions.LocalCache,
                    subscription =>
                    {
                        subscription.Options.Bind(serviceBus.GetSection("CacheInvalidation:LocalCache"));
                        subscription.ConfigureCreateOptions(
                            options => options.AutoDeleteOnIdle = TimeSpan.FromHours(1)
                        );
                    }
                );
            }
        );
    }

    private static void AddNotifications(this YetAnotherBusWrapperBuilder busBuilder, IConfigurationSection serviceBus)
    {
        busBuilder.AddTopic<CustomerNotified>(
            LogicalEntityNames.Topics.Notifications,
            topic =>
            {
                topic.Options.Bind(serviceBus.GetSection("Notifications"));
                topic.AddSubscription<CustomerNotifiedConsumer>(
                    LogicalEntityNames.Subscriptions.Email,
                    subscription => subscription.Options.Bind(serviceBus.GetSection("Notifications:Email"))
                );
            }
        );
    }
}
