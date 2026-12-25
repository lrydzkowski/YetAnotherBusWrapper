using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.LoadTests.Common.Consumers;
using YetAnotherBusWrapper.LoadTests.Common.Messages;

namespace YetAnotherBusWrapper.LoadTests.QueueConsumerApi;

public sealed class QueueTestMessageConsumer : IMessageConsumer<QueueTestMessage>
{
    private readonly ReceivedMessageRecorder _recorder;

    public QueueTestMessageConsumer(ReceivedMessageRecorder recorder)
    {
        _recorder = recorder;
    }

    public Task ConsumeAsync(QueueTestMessage message, MessageContext context, CancellationToken cancellationToken)
    {
        _recorder.Record(message.SentAt);

        return Task.CompletedTask;
    }
}
