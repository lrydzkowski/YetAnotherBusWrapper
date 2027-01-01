using System.Security.Cryptography;

namespace YetAnotherBusWrapper.Naming;

internal sealed class ProcessInstanceNameProvider : IInstanceNameProvider
{
    private const int InstanceNameLength = 16;

    private readonly string _instanceName = RandomNumberGenerator.GetHexString(InstanceNameLength, lowercase: true);

    public string GetInstanceName()
    {
        return _instanceName;
    }
}
