using YetAnotherBusWrapper.Tests.Integration.Common.Context;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data;

public record NamespacesContext(
    TestCaseScope Scope,
    string FirstWebSocketConnectionString,
    string SecondWebSocketConnectionString
);
