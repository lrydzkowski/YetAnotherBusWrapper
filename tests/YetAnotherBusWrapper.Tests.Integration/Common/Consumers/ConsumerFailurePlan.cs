using Argon;
using YetAnotherBusWrapper.Abstractions;

namespace YetAnotherBusWrapper.Tests.Integration.Common.Consumers;

public record ConsumerFailurePlan(
    int FailingDeliveryCount,
    [property: JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    string? FailingOrderId = null,
    [property: JsonIgnore]
    Func<MessageContext, CancellationToken, Task>? FailAsync = null
)
{
    public static ConsumerFailurePlan Never { get; } = new(0);

    public static ConsumerFailurePlan Always { get; } = new(int.MaxValue);

    public bool ShouldFail(string orderId, int deliveryCount)
    {
        if (FailingOrderId is not null && FailingOrderId != orderId)
        {
            return false;
        }

        return deliveryCount <= FailingDeliveryCount;
    }
}
