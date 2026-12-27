namespace YetAnotherBusWrapper.LoadTests.Common.Diagnostics;

public sealed record GarbageCollectionReport(HeapStatistics Before, HeapStatistics After);
