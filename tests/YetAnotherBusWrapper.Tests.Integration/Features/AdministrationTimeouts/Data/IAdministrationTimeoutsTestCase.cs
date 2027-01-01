using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationTimeouts.Data;

public interface IAdministrationTimeoutsTestCase
{
    int TestCaseId { get; }
    int? CancelStartupAfterRequests { get; }
    void ConfigureNamespace(NamespaceOptions options);
    void RegisterEntities(YetAnotherBusWrapperBuilder builder);
}
