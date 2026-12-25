using YetAnotherBusWrapper.Naming;

namespace YetAnotherBusWrapper.Tests.Integration.Internals.Naming;

public class EntityKindExtensionsTests
{
    [Fact]
    public void ToLogName_ShouldThrowForUndefinedKind()
    {
        const EntityKind kind = (EntityKind)99;

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => kind.ToLogName());

        Assert.Equal(kind, exception.ActualValue);
    }
}
