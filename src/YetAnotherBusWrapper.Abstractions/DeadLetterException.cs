namespace YetAnotherBusWrapper.Abstractions;

public sealed class DeadLetterException : Exception
{
    public DeadLetterException(string reason, string? description = null, Exception? innerException = null)
        : base(description ?? reason, innerException)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        Reason = reason;
        Description = description;
    }

    public string Reason { get; }

    public string? Description { get; }
}
