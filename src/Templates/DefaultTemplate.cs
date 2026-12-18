using Kwerty.DviZe.Logging.Console.Templates.Components;

namespace Kwerty.DviZe.Logging.Console.Templates;

public sealed class DefaultTemplate : DviZeConsoleTemplate, IDefaultTemplate
{
    readonly DefaultAnsiStyle ansiStyle = new();
    readonly DefaultTimestampField timestampField = new();
    readonly DefaultLogLevelField logLevelField = new();
    readonly DefaultCategoryField categoryField = new();
    readonly DefaultEventIdField eventIdField = new();
    readonly DefaultMessageField messageField = new();
    readonly DefaultScopeBlock scopeBlock = new();
    readonly DefaultExceptionBlock exceptionBlock = new();

    public override void Reset(DviZeConsoleOptions options)
    {
        base.Reset(options);
        ansiStyle.Reset(options);
        timestampField.Reset(options);
        logLevelField.Reset(options);
        categoryField.Reset(options);
        eventIdField.Reset(options);
        messageField.Reset(options);
        scopeBlock.Reset(options);
        exceptionBlock.Reset(options);
    }

    IStyleComponent IDefaultTemplate.Style => ansiStyle;

    ITimestampComponent IDefaultTemplate.Timestamp => timestampField;

    ILogLevelComponent IDefaultTemplate.LogLevel => logLevelField;

    ICategoryComponent IDefaultTemplate.Category => categoryField;

    IEventIdComponent IDefaultTemplate.EventId => eventIdField;

    IMessageComponent IDefaultTemplate.Message => messageField;

    IScopeComponent IDefaultTemplate.Scope => scopeBlock;

    IExceptionComponent IDefaultTemplate.Exception => exceptionBlock;

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        ansiStyle.Write(in logEntry, writer);

        if (timestampField.HasValue(in logEntry))
        {
            timestampField.Write(in logEntry, writer);
            writer.Write(' ');
        }

        logLevelField.Write(in logEntry, writer);
        writer.Write(' ');

        if (categoryField.HasValue(in logEntry))
        {
            categoryField.Write(in logEntry, writer);
        }

        if (eventIdField.HasValue(in logEntry))
        {
            writer.Write('[');
            eventIdField.Write(in logEntry, writer);
            writer.Write(']');
        }

        if (messageField.HasValue(in logEntry))
        {
            writer.Write(' ');
            messageField.Write(in logEntry, writer);
        }

        writer.NextBlock();
        ansiStyle.Write(in logEntry, writer);
        scopeBlock.Write(in logEntry, writer);

        writer.NextBlock();
        ansiStyle.Write(in logEntry, writer);
        exceptionBlock.Write(in logEntry, writer);
    }
}
