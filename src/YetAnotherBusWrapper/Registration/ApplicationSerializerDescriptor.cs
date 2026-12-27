using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Registration;

internal static class ApplicationSerializerDescriptor
{
    public static ServiceDescriptor Create<TSerializer>()
        where TSerializer : class, IMessageSerializer
    {
        if (typeof(TSerializer) == typeof(JsonMessageSerializer))
        {
            return ServiceDescriptor.Singleton<IMessageSerializer>(CreateJsonMessageSerializer);
        }

        return ServiceDescriptor.Singleton<IMessageSerializer, TSerializer>();
    }

    private static JsonMessageSerializer CreateJsonMessageSerializer(IServiceProvider serviceProvider)
    {
        IOptions<MessageSerializerOptions> options =
            serviceProvider.GetRequiredService<IOptions<MessageSerializerOptions>>();

        return new JsonMessageSerializer(options.Value.JsonSerializerOptions);
    }
}
