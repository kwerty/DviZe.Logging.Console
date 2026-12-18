using Kwerty.DviZe.Logging.Console;
using Kwerty.DviZe.Logging.Console.Templates;
using Kwerty.DviZe.Logging.Console.Templates.Components;

namespace CustomTemplateExampleApp1;

public class CustomTemplate : DviZeConsoleTemplate, IDefaultTemplate // Implement IDefaultTemplate for compatibility with built-in composers.
{
    readonly DefaultAnsiStyle ansiStyle = new();
    readonly DefaultTimestampField timestampField = new();
    readonly DefaultLogLevelField logLevelField = new();
    readonly AnsiStyle ansiReset = new();
    readonly DefaultMessageField messageField = new();
    readonly DefaultScopeBlock scopeBlock = new();
    readonly DefaultExceptionBlock exceptionBlock = new();

    public override void Reset(DviZeConsoleOptions options)
    {
        base.Reset(options);
        ansiStyle.Reset(options);
        timestampField.Reset(options);
        logLevelField.Reset(options);
        ansiReset.Reset(options);
        messageField.Reset(options);
        scopeBlock.Reset(options);
        exceptionBlock.Reset(options);
    }

    IStyleComponent IDefaultTemplate.Style => ansiStyle;

    ITimestampComponent IDefaultTemplate.Timestamp => timestampField;

    IMessageComponent IDefaultTemplate.Message => messageField;

    IScopeComponent IDefaultTemplate.Scope => scopeBlock;

    IExceptionComponent IDefaultTemplate.Exception => exceptionBlock;

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        if (timestampField.HasValue(in logEntry))
        {
            timestampField.Write(in logEntry, writer);
            writer.Write(" » ");
        }

        // Unlike DefaultTemplate, this one only styles the log level portion.
        ansiStyle.Write(in logEntry, writer);

        logLevelField.Write(in logEntry, writer);

        // This removes the styling.
        ansiReset.Write(in logEntry, writer);

        if (messageField.HasValue(in logEntry))
        {
            writer.Write(' ');
            messageField.Write(in logEntry, writer);
        }

        writer.NextBlock();
        scopeBlock.Write(in logEntry, writer);

        writer.NextBlock();
        exceptionBlock.Write(in logEntry, writer);
    }
}
