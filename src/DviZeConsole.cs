using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Text;

namespace Kwerty.DviZe.Logging.Console;

public sealed class DviZeConsole<TTemplate> : ConsoleFormatter, IDisposable where TTemplate : DviZeConsoleTemplate, new()
{
    const int bufferTrimmingCapacity = 1024; // Same as the downstream buffer in Microsoft's ConsoleLogger.
    [ThreadStatic] static ThreadLocalState threadLocalState;
    DviZeConsoleOptions options;
    readonly IDisposable optionsSubscription;

    internal DviZeConsole(string name, IOptionsMonitor<DviZeConsoleOptions> optionsMonitor)
        : base(name)
    {
        options = optionsMonitor.Get(Name);

        if (OperatingSystem.IsWindows()
            && options.EffectiveColorBehavior == LoggerColorBehavior.Enabled)
        {
            EnableAnsiOnWindows();
        }

        optionsSubscription = optionsMonitor.OnChange((opts, name) =>
        {
            if (name == Name)
            {
                options = opts;
            }
        });
    }

    public override void Write<TState>(in LogEntry<TState> logEntry, IExternalScopeProvider scopeProvider, TextWriter textWriter)
    {
        var options = this.options; // Snapshot.
        var state = threadLocalState ??= new ThreadLocalState();

        // Writing a log entry can trigger another (eg.. a ToString() triggers an EF Core lazy load, which itself logs).
        var isNested = state.depth > 0;

        // A nested entry is allocated its own state, as the entry that triggered it still holds the thread-local one.
        var entryState = isNested
            ? new EntryState()
            : state.entryState;

        state.depth++;

        try
        {
            entryState.namespaceResolver.Reset(options);
            entryState.template.Reset(options);
            entryState.writer.Reset(entryState.buffer, options);

            if (!typeof(TState).IsValueType // Avoids unnecessary boxing.
                && logEntry.State is BufferedLogRecord bufferedRecord)
            {
                var dviZeLogEntry = new DviZeConsoleLogEntry<object>(scopeProvider: null, entryState.namespaceResolver)
                {
                    WasBuffered = true,
                    Timestamp = options.UseUtcTimestamp ? bufferedRecord.Timestamp : bufferedRecord.Timestamp.ToLocalTime(),
                    LogLevel = bufferedRecord.LogLevel,
                    Category = logEntry.Category,
                    EventId = bufferedRecord.EventId,
                    State = bufferedRecord.Attributes,
                    BufferedMessage = !string.IsNullOrEmpty(bufferedRecord.FormattedMessage) ? bufferedRecord.FormattedMessage : null,
                    BufferedExceptionString = !string.IsNullOrEmpty(bufferedRecord.Exception) ? bufferedRecord.Exception : null,
                };
                WriteCore(in dviZeLogEntry, entryState, textWriter, options);
            }
            else
            {
                var dviZeLogEntry = new DviZeConsoleLogEntry<TState>(scopeProvider, entryState.namespaceResolver)
                {
                    Timestamp = options.UseUtcTimestamp ? DateTimeOffset.UtcNow : DateTimeOffset.Now,
                    LogLevel = logEntry.LogLevel,
                    Category = logEntry.Category,
                    EventId = logEntry.EventId,
                    State = logEntry.State,
                    Exception = logEntry.Exception,
                    MessageFormatter = logEntry.Formatter,
                };
                WriteCore(in dviZeLogEntry, entryState, textWriter, options);
            }
        }
        finally
        {
            if (!isNested) // A nested entry's state needs no cleaning up, as it's being discarded.
            {
                var builder = entryState.buffer.GetStringBuilder();

                if (builder.Capacity > bufferTrimmingCapacity) // At this size, replacing is cheaper than clearing.
                {
                    entryState.writer.ReleaseTextWriter();
                    entryState.buffer = new StringWriter(new StringBuilder(bufferTrimmingCapacity));
                }
                else
                {
                    builder.Clear();
                }
            }

            state.depth--;
        }
    }

    static void WriteCore<TState>(in DviZeConsoleLogEntry<TState> dviZeLogEntry, EntryState entryState, TextWriter textWriter, DviZeConsoleOptions options)
    {
        foreach (var composer in options.composers)
        {
            ((IDviZeConsoleComposer<TTemplate>)composer).Compose(in dviZeLogEntry, entryState.template);
        }

        entryState.template.Write(in dviZeLogEntry, entryState.writer);

        entryState.writer.NextBlock();

        // Each entry is written to its own buffer, then copied to textWriter in a single write, so entries never
        // interleave, and an exception thrown while writing leaves nothing partially written.
        textWriter.Write(entryState.buffer.GetStringBuilder());
    }

    static void EnableAnsiOnWindows()
    {
        var handle = Win32.GetStdHandle(Win32.STD_OUTPUT_HANDLE);

        if (Win32.GetConsoleMode(handle, out var mode)
            && (mode & Win32.ENABLE_VIRTUAL_TERMINAL_PROCESSING) == 0)
        {
            Win32.SetConsoleMode(handle, mode | Win32.ENABLE_VIRTUAL_TERMINAL_PROCESSING);
        }
    }

    public void Dispose()
    {
        optionsSubscription.Dispose();
    }

    sealed class ThreadLocalState
    {
        public readonly EntryState entryState = new();
        public int depth;
    }

    sealed class EntryState
    {
        public readonly DviZeConsoleNamespaceResolver namespaceResolver = new();
        public readonly TTemplate template = new();
        public readonly DviZeConsoleWriter writer = new();
        public StringWriter buffer = new();
    }
}
