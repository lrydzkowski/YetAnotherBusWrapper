using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Sending;

internal sealed record SenderEntityState(bool Enabled, bool BestEffort, IMessageSerializer? MessageSerializer);
