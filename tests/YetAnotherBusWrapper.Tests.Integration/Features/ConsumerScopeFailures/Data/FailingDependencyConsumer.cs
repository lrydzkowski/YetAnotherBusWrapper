using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data;

public sealed class FailingDependencyConsumer : IMessageConsumer<OrderPlaced>
{
    private readonly FailingConsumer _consumer;

    public FailingDependencyConsumer(FailingConsumer consumer, DisposalFailingDependency dependency)
    {
        ArgumentNullException.ThrowIfNull(dependency);
        _consumer = consumer;
    }

    public Task ConsumeAsync(OrderPlaced message, MessageContext context, CancellationToken cancellationToken)
    {
        return _consumer.ConsumeAsync(message, context, cancellationToken);
    }
}
