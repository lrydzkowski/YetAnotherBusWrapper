namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers a namespace whose name contains only a space.
// Expect: Registration fails with ArgumentException about the 'name' parameter.
internal class T35BlankNamespaceName : IRegistrationRulesTestCase
{
    public int TestCaseId => 35;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddNamespace(" ");
    }
}
