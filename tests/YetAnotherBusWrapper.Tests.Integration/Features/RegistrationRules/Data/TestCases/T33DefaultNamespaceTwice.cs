namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers the default namespace twice.
// Expect: Registration fails with InvalidOperationException saying the default namespace is already registered.
internal class T33DefaultNamespaceTwice : IRegistrationRulesTestCase
{
    public int TestCaseId => 33;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddNamespace();
        builder.AddNamespace();
    }
}
