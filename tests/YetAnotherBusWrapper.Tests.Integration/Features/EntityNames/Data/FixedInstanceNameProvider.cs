using YetAnotherBusWrapper.Naming;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data;

internal sealed class FixedInstanceNameProvider : IInstanceNameProvider
{
    public const string InstanceName = "fixed-instance-01";

    public string GetInstanceName()
    {
        return InstanceName;
    }
}
