using YetAnotherBusWrapper.Abstractions;

namespace YetAnotherBusWrapper.Sending;

internal sealed class SendProgress
{
    private readonly List<int> _oversizedMessageIndexes = [];
    private readonly List<string> _sentMessageIds = [];

    public int SentMessageCount => _sentMessageIds.Count;

    public void AddSent(IEnumerable<string> messageIds)
    {
        _sentMessageIds.AddRange(messageIds);
    }

    public void AddOversized(int index)
    {
        _oversizedMessageIndexes.Add(index);
    }

    public SendResult ToCompletedResult()
    {
        return ToResult(GetCompletedStatus());
    }

    public SendResult ToFailedResult()
    {
        return ToResult(SendStatus.Failed);
    }

    private SendStatus GetCompletedStatus()
    {
        if (_oversizedMessageIndexes.Count == 0)
        {
            return SendStatus.Sent;
        }

        return _sentMessageIds.Count == 0 ? SendStatus.Skipped : SendStatus.PartiallySent;
    }

    private SendResult ToResult(SendStatus status)
    {
        return new SendResult(status, _sentMessageIds) { OversizedMessageIndexes = _oversizedMessageIndexes };
    }
}
