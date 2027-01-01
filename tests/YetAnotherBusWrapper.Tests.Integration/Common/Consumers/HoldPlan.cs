namespace YetAnotherBusWrapper.Tests.Integration.Common.Consumers;

public record HoldPlan(int TargetConcurrency, TimeSpan Timeout, bool ObservesCancellation = true)
{
    public static HoldPlan For(TimeSpan timeout)
    {
        return new HoldPlan(int.MaxValue, timeout);
    }
}
