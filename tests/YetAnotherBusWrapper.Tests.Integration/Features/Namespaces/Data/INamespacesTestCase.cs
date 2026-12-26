namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data;

public interface INamespacesTestCase
{
    int TestCaseId { get; }
    IReadOnlyList<string> ExistingQueues { get; }
    IReadOnlyList<NamespacesOrder> Orders { get; }
    void Register(YetAnotherBusWrapperBuilder builder, NamespacesContext context);
    void ChangeSettingsAfterStart();
}
