namespace YetAnotherBusWrapper.LoadTests.Common.Messages;

public sealed record QueueTestMessage(DateTimeOffset SentAt, string Payload);
