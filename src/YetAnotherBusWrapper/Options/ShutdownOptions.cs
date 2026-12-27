namespace YetAnotherBusWrapper.Options;

public sealed class ShutdownOptions
{
    public TimeSpan ConsumerStopTimeout { get; set; } = TimeSpan.FromSeconds(15);

    public TimeSpan EntityDeletionTimeout { get; set; } = TimeSpan.FromSeconds(10);
}
