using Microsoft.Extensions.Options;

namespace YetAnotherBusWrapper.Options;

internal sealed class EntityEnabledReader
{
    private readonly IOptionsMonitor<QueueOptions> _queueOptions;
    private readonly IOptionsMonitor<TopicOptions> _topicOptions;
    private readonly OptionsFactory<QueueOptions> _unvalidatedQueueOptionsFactory;
    private readonly OptionsFactory<TopicOptions> _unvalidatedTopicOptionsFactory;

    public EntityEnabledReader(
        IOptionsMonitor<QueueOptions> queueOptions,
        IEnumerable<IConfigureOptions<QueueOptions>> queueConfigurations,
        IEnumerable<IPostConfigureOptions<QueueOptions>> queuePostConfigurations,
        IOptionsMonitor<TopicOptions> topicOptions,
        IEnumerable<IConfigureOptions<TopicOptions>> topicConfigurations,
        IEnumerable<IPostConfigureOptions<TopicOptions>> topicPostConfigurations
    )
    {
        _queueOptions = queueOptions;
        _topicOptions = topicOptions;
        _unvalidatedQueueOptionsFactory = new OptionsFactory<QueueOptions>(
            queueConfigurations,
            queuePostConfigurations
        );
        _unvalidatedTopicOptionsFactory = new OptionsFactory<TopicOptions>(
            topicConfigurations,
            topicPostConfigurations
        );
    }

    public bool IsQueueEnabled(string logicalEntityName)
    {
        return IsEnabled(
            () => _queueOptions.Get(logicalEntityName).Enabled,
            () => _unvalidatedQueueOptionsFactory.Create(logicalEntityName).Enabled
        );
    }

    public bool IsTopicEnabled(string logicalEntityName)
    {
        return IsEnabled(
            () => _topicOptions.Get(logicalEntityName).Enabled,
            () => _unvalidatedTopicOptionsFactory.Create(logicalEntityName).Enabled
        );
    }

    private static bool IsEnabled(Func<bool> readValidated, Func<bool> readUnvalidated)
    {
        try
        {
            return readValidated();
        }
        catch (OptionsValidationException)
        {
            return IsEnabledWithoutValidation(readUnvalidated);
        }
    }

    private static bool IsEnabledWithoutValidation(Func<bool> readUnvalidated)
    {
        try
        {
            return readUnvalidated();
        }
        catch (OptionsValidationException)
        {
            return true;
        }
    }
}
