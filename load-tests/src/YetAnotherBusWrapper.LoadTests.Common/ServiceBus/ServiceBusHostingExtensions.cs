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
            (bus, configuration) =>
            {
                bus.AddTestQueue(configuration);
                bus.AddTestTopic(configuration);
            }
        );
    }

    public static IHostApplicationBuilder AddTestQueueConsumer<TConsumer>(this IHostApplicationBuilder builder)
        where TConsumer : class, IMessageConsumer<QueueTestMessage>
    {
        return builder.AddServiceBus(
            (bus, configuration) =>
            {
                bus.AddTestQueue(configuration);
                bus.AddQueueConsumer<TConsumer, QueueTestMessage>()
                    .Configure(options => options.MaxConcurrentCalls = MaxConcurrentCalls);
            }
        );
    }

    public static IHostApplicationBuilder AddTestTopicConsumer<TConsumer>(this IHostApplicationBuilder builder)
        where TConsumer : class, IMessageConsumer<TopicTestMessage>
    {
        return builder.AddServiceBus(
            (bus, configuration) =>
            {
                bus.AddTestTopic(configuration);
                bus.AddTopicConsumer<TConsumer, TopicTestMessage>(SubscriptionName)
                    .Configure(
                        options =>
                        {
                            options.SubscriptionName = SubscriptionName;
                            options.CreateOnStartup = true;
                            options.MaxConcurrentCalls = MaxConcurrentCalls;
                        }
                    )
                    .Bind(configuration);
            }
        );
    }

    private static IHostApplicationBuilder AddServiceBus(
        this IHostApplicationBuilder builder,
        Action<YetAnotherBusWrapperBuilder, IConfigurationSection> configure
    )
    {
        builder.Services.TryAddSingleton<TokenCredential>(
            _ => new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned)
        );
        builder.Services.AddYetAnotherBusWrapper(
            bus => configure(bus, builder.Configuration.GetSection(SectionName))
        );
        builder.Services.AddHealthChecks().AddYetAnotherBusWrapper();

        return builder;
    }

    private static void AddTestQueue(this YetAnotherBusWrapperBuilder bus, IConfigurationSection configuration)
    {
        OptionsBuilder<QueueOptions> queue = bus.AddQueue<QueueTestMessage>(QueueName)
            .Configure(
                options =>
                {
                    options.QueueName = QueueName;
                    options.CreateOnStartup = true;
                }
            )
            .Bind(configuration);
        if (UsesManagedIdentity(configuration))
        {
            queue.Configure<TokenCredential>((options, credential) => options.Credential = credential);
        }
    }

    private static void AddTestTopic(this YetAnotherBusWrapperBuilder bus, IConfigurationSection configuration)
    {
        OptionsBuilder<TopicOptions> topic = bus.AddTopic<TopicTestMessage>(TopicName)
            .Configure(
                options =>
                {
                    options.TopicName = TopicName;
                    options.CreateOnStartup = true;
                }
            )
            .Bind(configuration);
        if (UsesManagedIdentity(configuration))
        {
            topic.Configure<TokenCredential>((options, credential) => options.Credential = credential);
        }
    }

    private static bool UsesManagedIdentity(IConfigurationSection configuration)
    {
        return !string.IsNullOrWhiteSpace(configuration["FullyQualifiedNamespace"]);
    }
}
