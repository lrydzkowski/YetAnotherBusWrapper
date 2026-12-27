using Azure.Core;
using Azure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.LoadTests.Common.Messages;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.LoadTests.Common.ServiceBus;

public static class ServiceBusHostingExtensions
{
    private const string SectionName = "ServiceBus";
    private const string QueueName = "sbq-load-test";
    private const string TopicName = "sbt-load-test";
    private const string SubscriptionName = "sbs-load-test";
    private const int MaxConcurrentCalls = 16;

    public static IHostApplicationBuilder AddTestSenders(this IHostApplicationBuilder builder)
    {
        return builder.AddServiceBus(
            bus =>
            {
                bus.AddQueue<QueueTestMessage>(QueueName);
                bus.AddTopic<TopicTestMessage>(TopicName);
            }
        );
    }

    public static IHostApplicationBuilder AddTestQueueConsumer<TConsumer>(this IHostApplicationBuilder builder)
        where TConsumer : class, IMessageConsumer<QueueTestMessage>
    {
        return builder.AddServiceBus(
            bus => bus.AddQueue<QueueTestMessage>(
                QueueName,
                queue => queue.AddConsumer<TConsumer>()
                    .Configure(options => options.MaxConcurrentCalls = MaxConcurrentCalls)
            )
        );
    }

    public static IHostApplicationBuilder AddTestTopicConsumer<TConsumer>(this IHostApplicationBuilder builder)
        where TConsumer : class, IMessageConsumer<TopicTestMessage>
    {
        return builder.AddServiceBus(
            bus => bus.AddTopic<TopicTestMessage>(
                TopicName,
                topic => topic.AddSubscription<TConsumer>(
                    SubscriptionName,
                    subscription => subscription.Options.Configure(
                        options => options.MaxConcurrentCalls = MaxConcurrentCalls
                    )
                )
            )
        );
    }

    private static IHostApplicationBuilder AddServiceBus(
        this IHostApplicationBuilder builder,
        Action<YetAnotherBusWrapperBuilder> addEntities
    )
    {
        builder.Services.TryAddSingleton<TokenCredential>(
            _ => new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned)
        );
        builder.Services.AddYetAnotherBusWrapper(
            bus =>
            {
                bus.AddTestNamespace(builder.Configuration.GetSection(SectionName));
                addEntities(bus);
            }
        );
        builder.Services.AddHealthChecks().AddYetAnotherBusWrapper();

        return builder;
    }

    private static void AddTestNamespace(this YetAnotherBusWrapperBuilder bus, IConfigurationSection configuration)
    {
        OptionsBuilder<NamespaceOptions> testNamespace = bus.AddNamespace()
            .Configure(
                options =>
                {
                    options.CreateOnStartup = true;
                    options.FailStartupOnProvisioningError = true;
                }
            )
            .Bind(configuration);
        if (UsesManagedIdentity(configuration))
        {
            testNamespace.Configure<TokenCredential>((options, credential) => options.Credential = credential);
        }
    }

    private static bool UsesManagedIdentity(IConfigurationSection configuration)
    {
        return !string.IsNullOrWhiteSpace(configuration["FullyQualifiedNamespace"]);
    }
}
