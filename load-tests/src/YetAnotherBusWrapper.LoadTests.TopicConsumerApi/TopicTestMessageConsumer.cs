using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.LoadTests.Common.Consumers;
using YetAnotherBusWrapper.LoadTests.Common.Messages;

namespace YetAnotherBusWrapper.LoadTests.TopicConsumerApi;

public sealed class TopicTestMessageConsumer : IMessageConsumer<TopicTestMessage>
{
    private readonly ReceivedMessageRecorder _recorder;

    public TopicTestMessageConsumer(ReceivedMessageRecorder recorder)
    {
        _recorder = recorder;
    }

    public Task ConsumeAsync(TopicTestMessage message, MessageContext context, CancellationToken cancellationToken)
    {
        _recorder.Record(message.SentAt);

        return Task.CompletedTask;
    }
}
