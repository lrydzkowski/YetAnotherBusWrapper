namespace YetAnotherBusWrapper.LoadTests.Common.Messages;

public sealed record TopicTestMessage(DateTimeOffset SentAt, string Payload);
