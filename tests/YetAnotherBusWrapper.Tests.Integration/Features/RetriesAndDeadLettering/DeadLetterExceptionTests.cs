using YetAnotherBusWrapper.Abstractions;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering;

public class DeadLetterExceptionTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldThrowArgumentException_WhenReasonIsNullOrWhiteSpace(string? reason)
    {
        ArgumentException exception = Assert.ThrowsAny<ArgumentException>(() => new DeadLetterException(reason!));

        Assert.Equal("reason", exception.ParamName);
    }

    [Theory]
    [InlineData("The order can't be processed.", "The order can't be processed.")]
    [InlineData(null, "OrderRejected")]
    public void Constructor_ShouldExposeReasonDescriptionAndInnerException(string? description, string expectedMessage)
    {
        InvalidOperationException innerException = new();

        DeadLetterException exception = new("OrderRejected", description, innerException);

        Assert.Equal("OrderRejected", exception.Reason);
        Assert.Equal(description, exception.Description);
        Assert.Equal(expectedMessage, exception.Message);
        Assert.Same(innerException, exception.InnerException);
    }
}
