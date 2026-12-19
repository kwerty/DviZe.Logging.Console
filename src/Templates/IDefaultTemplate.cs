using Kwerty.DviZe.Logging.Console.Templates.Components;
using Microsoft.Extensions.Logging;
using System;

namespace Kwerty.DviZe.Logging.Console.Templates;

public interface IDefaultTemplate : IDviZeConsoleTemplate
{
    private static readonly StylePlaceholder stylePlaceholder = new();
    private static readonly TimestampPlaceholder timestampPlaceholder = new();
    private static readonly LogLevelPlaceholder logLevelPlaceholder = new();
    private static readonly CategoryPlaceholder categoryPlaceholder = new();
    private static readonly EventIdPlaceholder eventIdPlaceholder = new();
    private static readonly MessagePlaceholder messagePlaceholder = new();
    private static readonly ScopePlaceholder scopePlaceholder = new();
    private static readonly ExceptionPlaceholder exceptionPlaceholder = new();

    IStyleComponent Style => stylePlaceholder;

    ITimestampComponent Timestamp => timestampPlaceholder;

    ILogLevelComponent LogLevel => logLevelPlaceholder;

    ICategoryComponent Category => categoryPlaceholder;

    IEventIdComponent EventId => eventIdPlaceholder;

    IMessageComponent Message => messagePlaceholder;

    IScopeComponent Scope => scopePlaceholder;

    IExceptionComponent Exception => exceptionPlaceholder;

    private sealed class StylePlaceholder : IStyleComponent
    {
        public DviZeConsoleColor ForegroundColor { set => _ = value; }

        public DviZeConsoleColor BackgroundColor { set => _ = value; }

        public bool ExtendBackgroundColorToEndOfLine { set => _ = value; }

        public bool SwapForegroundAndBackgroundColors { set => _ = value; }

        public bool BoldOrIntense { set => _ = value; }

        public bool Dim { set => _ = value; }

        public bool Italic { set => _ = value; }

        public DviZeConsoleUnderlineStyle UnderlineStyle { set => _ = value; }

        public DviZeConsoleColor UnderlineColor { set => _ = value; }

        public bool Strikethrough { set => _ = value; }

        public bool Overline { set => _ = value; }

        public bool Blink { set => _ = value; }

        public bool Hidden { set => _ = value; }
    }

    private sealed class TimestampPlaceholder : ITimestampComponent
    {
        public DateTimeOffset? Value { set => _ = value; }
    }

    private sealed class LogLevelPlaceholder : ILogLevelComponent;

    private sealed class CategoryPlaceholder : ICategoryComponent
    {
        public string Value { set => _ = value; }
    }

    private sealed class EventIdPlaceholder : IEventIdComponent
    {
        public EventId? Value { set => _ = value; }
    }

    private sealed class MessagePlaceholder : IMessageComponent
    {
        public string Value { set => _ = value; }
    }

    private sealed class ScopePlaceholder : IScopeComponent
    {
        public void AddItem(string item) { }
    }

    private sealed class ExceptionPlaceholder : IExceptionComponent
    {
        public string Value { set => _ = value; }
    }
}
