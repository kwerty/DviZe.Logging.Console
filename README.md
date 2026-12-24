# DviZe.Logging.Console

DviZeConsole is a custom `ConsoleFormatter` for the .NET `ConsoleLoggerProvider`, unlocking extensive customization without sacrificing hot-path performance. Targets .NET 10. Written in C#.

![DviZeConsole in Windows Terminal](docs/DviZeConsole.webp)\
*[AdvancedUsageExampleApp1](examples/AdvancedUsageExampleApp1/) – What's Uptime? A make-believe endpoint monitor.*

## Features

📐 Templates are C# classes, assembled from built-in or custom components. They let you decide which fields get written, in which order, and how they are styled.

🧩 Composers run before each log entry is written. They can change the field values and styles of the log entry's template, and surface information normally hidden away in log entry state (`TState`) and structured logging key/value pairs.

✂️ Built-in `StripNamespaceComposer` lets you strip namespaces down to what matters, eg.. `Kwerty.DviZe.Win.Hooks` becomes `Win.Hooks`.

🎨 Built-in `StyleComposer` lets you customize colors and other styles by category, namespace, class, event ID or log state type.

⚡ Designed for the hot path, allocating nothing of its own for a typical log entry.

## Usage

```csharp
// Installing DviZeConsole with a custom template.
// Defaults to DefaultTemplate when TTemplate is omitted.
loggingBuilder.AddDviZeConsole<YourCustomTemplate>(consoleBuilder =>
{
    consoleBuilder
        .AddComposer<YourCustomComposer>()
        .StripNamespace("Kwerty.DviZe")
        .UseStyleForNamespace("Microsoft", new DviZeConsoleStyle { ForegroundColor = DviZeConsoleColor.Cyan })
        .ConfigureBaseStyle(new DviZeConsoleStyle { ExtendBackgroundColorToEndOfLine = true })
        .ConfigureDefaultStyles(new Dictionary<LogLevel, DviZeConsoleStyle>()
        {
            [LogLevel.Trace] = new() { ForegroundColor = DviZeConsoleColor.White },
            [LogLevel.Debug] = new() { ForegroundColor = DviZeConsoleColor.White },
            [LogLevel.Information] = new() { ForegroundColor = DviZeConsoleColor.White },
            [LogLevel.Warning] = new() { ForegroundColor = DviZeConsoleColor.Black, BackgroundColor = DviZeConsoleColor.DarkYellow },
            [LogLevel.Error] = new() { ForegroundColor = DviZeConsoleColor.White, BackgroundColor = DviZeConsoleColor.DarkRed },
            [LogLevel.Critical] = new() { ForegroundColor = DviZeConsoleColor.White, BackgroundColor = DviZeConsoleColor.DarkRed, UnderlineStyle = DviZeConsoleUnderlineStyle.Single },
        });
});

// A minimalist template which writes only the timestamp and message to the console.
// Implements IDefaultTemplate for compatibility with built-in composers.
public class YourCustomTemplate : DviZeConsoleTemplate, IDefaultTemplate
{
    readonly DefaultAnsiStyle ansiStyle = new();
    readonly DefaultTimestampField timestampField = new();
    readonly DefaultMessageField messageField = new();

    // Templates are reused across log entries to keep the hot path allocation free.
    public override void Reset(DviZeConsoleOptions options)
    {
        base.Reset(options);
        ansiStyle.Reset(options);
        timestampField.Reset(options);
        messageField.Reset(options);
    }

    public IStyleComponent Style => ansiStyle;

    public ITimestampComponent Timestamp => timestampField;

    public IMessageComponent Message => messageField;

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        ansiStyle.Write(in logEntry, writer);
        timestampField.Write(in logEntry, writer);
        writer.Write(' ');
        messageField.Write(in logEntry, writer);
    }
}

// A custom composer which inspects log entry state (TState) for a sensitive-material flag and redacts the message accordingly.
public class YourCustomComposer : DviZeConsoleComposer, IDviZeConsoleComposer<YourCustomTemplate>
{
    public void Compose<TState>(in DviZeConsoleLogEntry<TState> logEntry, YourCustomTemplate template)
    {
        if (logEntry.TryGetState<YourCustomLogState>(out var customLogState)
            && customLogState.ContainsSensitiveMaterial)
        {
            template.Style.BackgroundColor = DviZeConsoleColor.DarkGray;
            template.Style.Italic = true;
            template.Message.Value = "[Redacted]";
        }
    }
}
```

## Examples

- [BasicUsageExampleApp1](examples/BasicUsageExampleApp1/): entry-level concepts.
- [StylesExampleApp1](examples/StylesExampleApp1/): style demo, from RGB colors to curly underlines.
- [ConfigurationExampleApp1](examples/ConfigurationExampleApp1/): appsettings.json integration.
- [CustomTemplateExampleApp1](examples/CustomTemplateExampleApp1/): writing your own template.
- [CustomComposerExampleApp1](examples/CustomComposerExampleApp1/): writing your own composers.
- [LogEntryStateExampleApp1](examples/LogEntryStateExampleApp1/): surfacing structured logging key/value pairs and log entry state.
- [AdvancedUsageExampleApp1](examples/AdvancedUsageExampleApp1/): a make-believe endpoint monitor.
- [BufferingExampleApp1](examples/BufferingExampleApp1/): plays nicely with Microsoft's log buffering.
