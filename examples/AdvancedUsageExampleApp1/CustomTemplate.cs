using Kwerty.DviZe.Logging.Console;
using Kwerty.DviZe.Logging.Console.Templates;
using Kwerty.DviZe.Logging.Console.Templates.Components;

namespace AdvancedUsageExampleApp1;

// IDefaultTemplate is implemented for compatibility with composers targeting it, the built-in ones included.
public class CustomTemplate : DviZeConsoleTemplate, IDefaultTemplate
{
    static readonly DviZeConsoleColor mutedTextColor = DviZeConsoleColor.Parse("#626C80"); // Dark gray.
    readonly AnsiStyle timestampStyle = new(new DviZeConsoleStyle { ForegroundColor = mutedTextColor });
    readonly DefaultAnsiStyle logLevelStyle = new(new DviZeConsoleStyle { SwapForegroundAndBackgroundColors = true, BoldOrIntense = true });
    readonly AnsiStyle categoryStyle = new(new DviZeConsoleStyle { ForegroundColor = mutedTextColor, BoldOrIntense = true });
    readonly DefaultAnsiStyle messageStyle = new();
    readonly AnsiStyle endpointInfoStyle = new(new DviZeConsoleStyle { ForegroundColor = mutedTextColor, Italic = true });
    readonly AnsiStyle exceptionStyle = new(new DviZeConsoleStyle { ForegroundColor = DviZeConsoleColor.Parse("#C86E7D"), BackgroundColor = DviZeConsoleColor.Parse("#2A1A1E"), ExtendBackgroundColorToEndOfLine = true }); // Rose, on burgundy.
    readonly BannerComponent bannerComponent = new();
    readonly DefaultTimestampField timestampField = new();
    readonly DefaultLogLevelField logLevelField = new();
    readonly PaddedCategoryField categoryField = new();
    readonly LatencyMeterComponent latencyMeterComponent = new();
    readonly DefaultMessageField messageField = new();
    readonly PingHistoryComponent pingHistoryComponent = new();
    readonly EndpointInfoComponent endpointInfoComponent = new();
    readonly DefaultExceptionBlock exceptionBlock = new();

    // Templates are reused across log entries to keep the hot path allocation free.
    public override void Reset(DviZeConsoleOptions options)
    {
        base.Reset(options);
        timestampStyle.Reset(options);
        logLevelStyle.Reset(options);
        categoryStyle.Reset(options);
        messageStyle.Reset(options);
        endpointInfoStyle.Reset(options);
        exceptionStyle.Reset(options);
        bannerComponent.Reset(options);
        timestampField.Reset(options);
        logLevelField.Reset(options);
        categoryField.Reset(options);
        latencyMeterComponent.Reset(options);
        messageField.Reset(options);
        pingHistoryComponent.Reset(options);
        endpointInfoComponent.Reset(options);
        exceptionBlock.Reset(options);
    }

    IStyleComponent IDefaultTemplate.Style => categoryStyle; // IDefaultTemplate's style is used for the category.

    public IStyleComponent MessageStyle => messageStyle; // MessageStyle is used for the latency meter too.

    public ITimestampComponent Timestamp => timestampField;

    public ILogLevelComponent LogLevel => logLevelField;

    public ICategoryComponent Category => categoryField;

    public IMessageComponent Message => messageField;

    public PingHistoryComponent PingHistory => pingHistoryComponent;

    public IExceptionComponent Exception => exceptionBlock;

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        // The banner is written alone.
        if (bannerComponent.HasValue(in logEntry))
        {
            bannerComponent.Write(in logEntry, writer);
            return;
        }

        // Timestamp.
        if (timestampField.HasValue(in logEntry))
        {
            timestampStyle.Write(in logEntry, writer);
            timestampField.Write(in logEntry, writer);

            writer.ResetStyle();
            writer.Write(' ');
        }

        // Log level.
        logLevelStyle.Write(in logEntry, writer);
        writer.Write(' '); // Padding.
        logLevelField.Write(in logEntry, writer);
        writer.Write(' '); // Padding.

        writer.ResetStyle();
        writer.Write(' ');

        // Category.
        categoryStyle.Write(in logEntry, writer);
        categoryField.Write(in logEntry, writer);

        // Latency meter.
        if (latencyMeterComponent.HasValue(in logEntry))
        {
            writer.ResetStyle();
            writer.Write(' ');

            messageStyle.Write(in logEntry, writer);
            latencyMeterComponent.Write(in logEntry, writer);
        }

        // Message.
        if (messageField.HasValue(in logEntry))
        {
            writer.ResetStyle();
            writer.Write(' ');

            messageStyle.Write(in logEntry, writer);
            messageField.Write(in logEntry, writer);
        }

        // Endpoint block.
        writer.NextBlock();
        if (endpointInfoComponent.HasValue(in logEntry))
        {
            endpointInfoStyle.Write(in logEntry, writer);
            writer.Write("╰──► ");

            if (pingHistoryComponent.HasValue(in logEntry))
            {
                writer.ResetStyle();
                pingHistoryComponent.Write(in logEntry, writer);

                writer.ResetStyle();
                writer.Write(' ');

                endpointInfoStyle.Write(in logEntry, writer);
            }

            endpointInfoComponent.Write(in logEntry, writer);
        }

        // Exception block.
        writer.NextBlock();
        exceptionStyle.Write(in logEntry, writer);
        exceptionBlock.Write(in logEntry, writer);
    }
}
