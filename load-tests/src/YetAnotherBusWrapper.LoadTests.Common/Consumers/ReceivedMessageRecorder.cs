using System.Diagnostics.Metrics;

namespace YetAnotherBusWrapper.LoadTests.Common.Consumers;

public sealed class ReceivedMessageRecorder
{
    public const string MeterName = "YetAnotherBusWrapper.LoadTests";

    private readonly Counter<long> _receivedMessages;
    private readonly Histogram<double> _endToEndLatency;
    private readonly TimeProvider _timeProvider;
    private long _count;

    public ReceivedMessageRecorder(IMeterFactory meterFactory, TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
        Meter meter = meterFactory.Create(MeterName);
        _receivedMessages = meter.CreateCounter<long>(
            "yabw.load_tests.consumer.messages.received",
            "{message}",
            "Number of messages received by the consumer."
        );
        _endToEndLatency = meter.CreateHistogram<double>(
            "yabw.load_tests.consumer.end_to_end_latency",
            "ms",
            "Time from when the Sender API created a message to when the consumer started handling it."
        );
    }

    public long Count => Interlocked.Read(ref _count);

    public void Record(DateTimeOffset sentAt)
    {
        _endToEndLatency.Record((_timeProvider.GetUtcNow() - sentAt).TotalMilliseconds);
        _receivedMessages.Add(1);
        Interlocked.Increment(ref _count);
    }
}
