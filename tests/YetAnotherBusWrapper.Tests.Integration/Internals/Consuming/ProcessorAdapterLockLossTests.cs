using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Consuming;

namespace YetAnotherBusWrapper.Tests.Integration.Internals.Consuming;

public class ProcessorAdapterLockLossTests
{
    private const string ConnectionString =
        "Endpoint=sb://localhost;SharedAccessKeyName=name;SharedAccessKey=key;UseDevelopmentEmulator=true;";
    private const string QueueName = "orders";

    private static readonly DateTimeOffset ActiveLock = TimeProvider.System.GetUtcNow().AddHours(1);
    private static readonly DateTimeOffset ExpiredLock = new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ProcessMessage_ShouldCancelLockLostToken_WhenLockIsLostWhileHandling(bool sessionsEnabled)
    {
        LockLossScenario scenario = CreateScenario(sessionsEnabled, ActiveLock);

        await scenario.ProcessAsync(
            async lockLostToken =>
            {
                Assert.False(lockLostToken.IsCancellationRequested);
                await scenario.LoseLockAsync();
                Assert.True(lockLostToken.IsCancellationRequested);
            }
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ProcessMessage_ShouldPassCancelledLockLostToken_WhenLockExpiredBeforeHandling(
        bool sessionsEnabled
    )
    {
        LockLossScenario scenario = CreateScenario(sessionsEnabled, ExpiredLock);

        await scenario.ProcessAsync(
            lockLostToken =>
            {
                Assert.True(lockLostToken.IsCancellationRequested);

                return Task.CompletedTask;
            }
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ProcessMessage_ShouldIgnoreLockLoss_WhenHandlingHasFinished(bool sessionsEnabled)
    {
        LockLossScenario scenario = CreateScenario(sessionsEnabled, ActiveLock);
        await scenario.ProcessAsync(_ => Task.CompletedTask);

        Exception? exception = await Record.ExceptionAsync(scenario.LoseLockAsync);

        Assert.Null(exception);
    }

    private static LockLossScenario CreateScenario(bool sessionsEnabled, DateTimeOffset lockedUntil)
    {
        return sessionsEnabled ? CreateSessionScenario(lockedUntil) : CreateMessageScenario(lockedUntil);
    }

    private static LockLossScenario CreateMessageScenario(DateTimeOffset lockedUntil)
    {
        TestMessageEventArgs args = new(CreateMessage(lockedUntil));

        return new LockLossScenario(
            async handleAsync =>
            {
                await using ServiceBusClient client = new(ConnectionString);
                await using TestProcessor processor = new(client);
                _ = new ServiceBusProcessorAdapter(processor, CreateHandlers(handleAsync), TimeProvider.System);

                await processor.RaiseMessageAsync(args);
            },
            args.LoseLockAsync
        );
    }

    private static LockLossScenario CreateSessionScenario(DateTimeOffset lockedUntil)
    {
        TestSessionMessageEventArgs args = new(CreateMessage(ActiveLock), new TestSessionReceiver(lockedUntil));

        return new LockLossScenario(
            async handleAsync =>
            {
                await using ServiceBusClient client = new(ConnectionString);
                await using TestSessionProcessor processor = new(client);
                _ = new ServiceBusSessionProcessorAdapter(
                    processor,
                    CreateHandlers(handleAsync),
                    TimeProvider.System
                );

                await processor.RaiseMessageAsync(args);
            },
            args.LoseLockAsync
        );
    }

    private static ProcessorHandlers CreateHandlers(Func<CancellationToken, Task> handleAsync)
    {
        return new ProcessorHandlers(
            (message, _) => handleAsync(message.LockLostToken),
            _ => Task.CompletedTask
        );
    }

    private static ServiceBusReceivedMessage CreateMessage(DateTimeOffset lockedUntil)
    {
        return ServiceBusModelFactory.ServiceBusReceivedMessage(messageId: "message-001", lockedUntil: lockedUntil);
    }

    private sealed record LockLossScenario(
        Func<Func<CancellationToken, Task>, Task> ProcessAsync,
        Func<Task> LoseLockAsync
    );

    private sealed class TestProcessor : ServiceBusProcessor
    {
        public TestProcessor(ServiceBusClient client)
            : base(client, QueueName, new ServiceBusProcessorOptions())
        {
        }

        public Task RaiseMessageAsync(ProcessMessageEventArgs args)
        {
            return OnProcessMessageAsync(args);
        }
    }

    private sealed class TestMessageEventArgs : ProcessMessageEventArgs
    {
        public TestMessageEventArgs(ServiceBusReceivedMessage message)
            : base(message, null, "processor", CancellationToken.None)
        {
        }

        public Task LoseLockAsync()
        {
            return OnMessageLockLostAsync(new MessageLockLostEventArgs(Message, null));
        }
    }

    private sealed class TestSessionProcessor : ServiceBusSessionProcessor
    {
        public TestSessionProcessor(ServiceBusClient client)
            : base(client, QueueName, new ServiceBusSessionProcessorOptions())
        {
        }

        public Task RaiseMessageAsync(ProcessSessionMessageEventArgs args)
        {
            return OnProcessSessionMessageAsync(args);
        }
    }

    private sealed class TestSessionMessageEventArgs : ProcessSessionMessageEventArgs
    {
        public TestSessionMessageEventArgs(ServiceBusReceivedMessage message, ServiceBusSessionReceiver receiver)
            : base(message, receiver, "processor", CancellationToken.None)
        {
        }

        public Task LoseLockAsync()
        {
            return OnSessionLockLostAsync(new SessionLockLostEventArgs(Message, SessionLockedUntil, null));
        }
    }

    private sealed class TestSessionReceiver : ServiceBusSessionReceiver
    {
        public TestSessionReceiver(DateTimeOffset sessionLockedUntil)
        {
            SessionLockedUntil = sessionLockedUntil;
        }

        public override DateTimeOffset SessionLockedUntil { get; }
    }
}
