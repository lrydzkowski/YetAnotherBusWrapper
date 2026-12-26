using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes.Data;

public sealed class ScopeTrackingConsumer : IMessageConsumer<OrderPlaced>
{
    private readonly int _consumerInstance;
    private readonly TrackedDependency _dependency;
    private readonly TrackedDependencyUser _dependencyUser;
    private readonly ScopeTracker _tracker;

    public ScopeTrackingConsumer(
        ScopeTracker tracker,
        TrackedDependency dependency,
        TrackedDependencyUser dependencyUser
    )
    {
        _tracker = tracker;
        _dependency = dependency;
        _dependencyUser = dependencyUser;
        _consumerInstance = tracker.RegisterConsumerInstance();
    }

    public Task ConsumeAsync(OrderPlaced message, MessageContext context, CancellationToken cancellationToken)
    {
        _tracker.Record(
            new ScopeEventDto(
                ScopeEventKind.Consumed,
                message.OrderId,
                _consumerInstance,
                _dependency.Instance,
                _dependencyUser.Dependency.Instance
            )
        );

        return Task.CompletedTask;
    }
}
