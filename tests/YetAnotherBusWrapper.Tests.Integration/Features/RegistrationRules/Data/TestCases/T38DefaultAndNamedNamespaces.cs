namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers the default namespace and namespaces 'billing' and 'shipping'.
// Expect: Registration succeeds.
internal class T38DefaultAndNamedNamespaces : IRegistrationRulesTestCase
{
    public int TestCaseId => 38;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddNamespace();
        builder.AddNamespace("billing");
        builder.AddNamespace("shipping");
    }
}
