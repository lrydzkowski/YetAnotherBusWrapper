namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers namespace 'billing' twice.
// Expect: Registration fails with InvalidOperationException saying namespace 'billing' is already registered.
internal class T34NamedNamespaceTwice : IRegistrationRulesTestCase
{
    public int TestCaseId => 34;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddNamespace("billing");
        builder.AddNamespace("billing");
    }
}
