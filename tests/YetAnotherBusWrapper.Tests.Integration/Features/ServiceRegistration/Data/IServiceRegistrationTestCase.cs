using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data;

public interface IServiceRegistrationTestCase
{
    int TestCaseId { get; }
    bool QueueExistsBeforeStart => false;
    IReadOnlyList<OrderPlaced> Orders => [];
    IReadOnlyList<ReportGenerated> Reports => [];
    void ConfigureFirstCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities);
    void ConfigureSecondCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities);
}
