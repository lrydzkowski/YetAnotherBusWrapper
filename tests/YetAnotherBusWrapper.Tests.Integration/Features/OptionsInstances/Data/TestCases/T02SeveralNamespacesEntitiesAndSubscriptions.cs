using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsInstances.Data.TestCases;

// Registers two namespaces, each with two queues that have a consumer and one topic with two subscriptions, then sends
// an order to each entity and runs the health checks.
// Expect: The callback of each options instance runs once during startup, whatever the number of registrations, and
// sending and the health checks don't run any callback again.
internal class T02SeveralNamespacesEntitiesAndSubscriptions : IOptionsInstancesTestCase
{
    public int TestCaseId => 2;

    public IReadOnlyList<string> SenderLogicalNames =>
        ["sales-orders", "sales-returns", "sales-events", "stock-orders", "stock-returns", "stock-events"];

    public OrderPlaced Message => new("order-001", 2, OrderStatus.New);

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope, OptionsCallbackCounter counter)
    {
        foreach (string namespaceName in (string[])["sales", "stock"])
        {
            NamespaceRegistrar registrar = new(builder, scope, counter, namespaceName);
            registrar.AddNamespace();
            registrar.AddQueue($"{namespaceName}-orders");
            registrar.AddQueue($"{namespaceName}-returns");
            registrar.AddTopic($"{namespaceName}-events");
        }
    }

    private sealed class NamespaceRegistrar
    {
        private readonly YetAnotherBusWrapperBuilder _builder;
        private readonly OptionsCallbackCounter _counter;
        private readonly string _namespaceName;
        private readonly TestCaseScope _scope;

        public NamespaceRegistrar(
            YetAnotherBusWrapperBuilder builder,
            TestCaseScope scope,
            OptionsCallbackCounter counter,
            string namespaceName
        )
        {
            _builder = builder;
            _scope = scope;
            _counter = counter;
            _namespaceName = namespaceName;
        }

        public void AddNamespace()
        {
            _builder.AddNamespace(_namespaceName)
                .Configure(
                    options =>
                    {
                        _counter.Count($"Namespace {_namespaceName}");
                        _scope.ConfigureNamespace(options);
                        options.CreateOnStartup = true;
                    }
                );
        }

        public void AddQueue(string logicalName)
        {
            _builder.AddQueue<OrderPlaced>(
                logicalName,
                queue =>
                {
                    queue.UseNamespace(_namespaceName);
                    queue.Options.Configure(
                        options =>
                        {
                            _counter.Count($"Queue {logicalName}");
                            options.QueueName = _scope.GetQueueName(logicalName);
                        }
                    );
                    queue.AddConsumer<RecordingConsumer<OrderPlaced>>()
                        .Configure(_ => _counter.Count($"Queue consumer {logicalName}"));
                }
            );
        }

        public void AddTopic(string logicalName)
        {
            _builder.AddTopic<OrderPlaced>(
                logicalName,
                topic =>
                {
                    topic.UseNamespace(_namespaceName);
                    topic.Options.Configure(
                        options =>
                        {
                            _counter.Count($"Topic {logicalName}");
                            options.TopicName = _scope.GetTopicName(logicalName);
                        }
                    );
                    topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                        "billing",
                        subscription => subscription.Options.Configure(
                            _ => _counter.Count($"Subscription {logicalName}/billing")
                        )
                    );
                    topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                        "shipping",
                        subscription => subscription.Options.Configure(
                            _ => _counter.Count($"Subscription {logicalName}/shipping")
                        )
                    );
                }
            );
        }
    }
}
