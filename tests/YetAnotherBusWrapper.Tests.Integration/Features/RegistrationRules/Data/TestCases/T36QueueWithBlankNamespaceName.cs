using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers a queue that uses a namespace whose name contains only a space.
// Expect: Registration fails with ArgumentException about the 'name' parameter.
internal class T36QueueWithBlankNamespaceName : IRegistrationRulesTestCase
{
    public int TestCaseId => 36;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders", queue => queue.UseNamespace(" "));
    }
}
