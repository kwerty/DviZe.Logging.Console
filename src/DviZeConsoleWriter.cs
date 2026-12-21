using Microsoft.Extensions.Logging.Console;
using System;
using System.IO;
using System.Text;

namespace Kwerty.DviZe.Logging.Console;

/// <summary>
/// Writes blocks of styled text to the console.
/// </summary>
/// <remarks>
/// A block occupies the full width of the console output, and contains one or more lines. A style set inside a block
/// applies to the text that follows it, carrying over to new lines, until another style replaces it or the block ends.
/// A style does not take effect until text or lines are written.
/// <para>
/// To give a block a background that fills its full width, call <see cref="SetStyle"/> before writing to it, with
/// <see cref="DviZeConsoleStyle.ExtendBackgroundColorToEndOfLine"/> set.
/// </para>
/// </remarks>
public sealed class DviZeConsoleWriter
{
    TextWriter textWriter;
    bool isConsole;
    bool isColorEnabled;
    LineState lineState;
    DviZeConsoleStyle baseStyle;
    DviZeConsoleStyle style;
    readonly StringBuilder styleCodes = new(64);
    bool isStyleOwed; // When set, styleCodes will be sent with the next text.
    char[] formatBuffer = new char[64];

    internal DviZeConsoleWriter()
    {
    }

    internal void Reset(TextWriter textWriter, DviZeConsoleOptions options)
    {
        this.textWriter = textWriter;
        isConsole = !System.Console.IsOutputRedirected;
        isColorEnabled = options.EffectiveColorBehavior == LoggerColorBehavior.Enabled;
        lineState = default;
        baseStyle = options.BaseStyle;
        style = default;
        isStyleOwed = default;
        styleCodes.Clear();
        SetStyleCore(default); // Builds an owed style from baseStyle, if colors are enabled.
    }

    // The writer may be reused across log entries, so textWriter needs to be released manually.
    internal void ReleaseTextWriter()
    {
        textWriter = null;
    }

    /// <summary>
    /// Advances to the next block.
    /// </summary>
    /// <remarks>If the current block is empty, it is dropped and nothing is written.</remarks>
    public void NextBlock()
    {
        if (lineState == LineState.HasText)
        {
            WriteLine();
        }

        lineState = default;
        SetStyleCore(default); // Builds an owed style from baseStyle, if colors are enabled.
    }

    /// <summary>
    /// Sets the style for the rest of the block.
    /// </summary>
    /// <param name="style">The style, composited over the base style.</param>
    /// <param name="compound"><see langword="true"/> to composite the style over the current one.</param>
    public void SetStyle(in DviZeConsoleStyle style, bool compound = false) => SetStyleCore(in style, compound);

    /// <summary>
    /// Resets the block's style.
    /// </summary>
    public void ResetStyle() => SetStyleCore(default);

    void SetStyleCore(in DviZeConsoleStyle newStyle, bool compound = false)
    {
        if (!isColorEnabled)
        {
            return;
        }

        style = DviZeConsoleStyle.Composite(compound ? style : baseStyle, newStyle);
        isStyleOwed = true;

        styleCodes.Clear()
            .Append("\e[0m"); // ANSI reset.

        if (style.ForegroundColor.HasValue)
        {
            styleCodes.Append(style.ForegroundColor.Value.foregroundCode);
        }

        if (style.BackgroundColor.HasValue)
        {
            styleCodes.Append(style.BackgroundColor.Value.backgroundCode);
        }

        if (style.SwapForegroundAndBackgroundColors == true)
        {
            styleCodes.Append("\e[7m");
        }

        if (style.BoldOrIntense == true)
        {
            styleCodes.Append("\e[1m");
        }

        if (style.Dim == true)
        {
            styleCodes.Append("\e[2m");
        }

        if (style.Italic == true)
        {
            styleCodes.Append("\e[3m");
        }

        var underlineCode = style.UnderlineStyle switch
        {
            DviZeConsoleUnderlineStyle.Single => "\e[4m",
            DviZeConsoleUnderlineStyle.Double => "\e[21m",
            DviZeConsoleUnderlineStyle.Curly => "\e[4:3m",
            DviZeConsoleUnderlineStyle.Dotted => "\e[4:4m",
            DviZeConsoleUnderlineStyle.Dashed => "\e[4:5m",
            _ => null,
        };

        if (underlineCode != null)
        {
            styleCodes.Append(underlineCode);
        }

        if (style.UnderlineColor.HasValue)
        {
            styleCodes.Append(style.UnderlineColor.Value.underlineColorCode);
        }

        if (style.Strikethrough == true)
        {
            styleCodes.Append("\e[9m");
        }

        if (style.Overline == true)
        {
            styleCodes.Append("\e[53m");
        }

        if (style.Blink == true)
        {
            styleCodes.Append("\e[5m");
        }

        if (style.Hidden == true)
        {
            styleCodes.Append("\e[8m");
        }
    }

    /// <summary>
    /// Writes <paramref name="buffer"/>.
    /// </summary>
    public void Write(ReadOnlySpan<char> buffer)
    {
        if (buffer.IsEmpty)
        {
            return;
        }

        if (lineState == LineState.WaitingForLf)
        {
            if (buffer.StartsWith('\n'))
            {
                buffer = buffer[1..];
            }

            lineState = LineState.Empty;
        }

        var isFirstLine = true;
        foreach (var line in buffer.EnumerateLines())
        {
            if (!isFirstLine)
            {
                WriteLine(); // Ends the line in a "clean break".
            }

            isFirstLine = false;

            if (!line.IsEmpty)
            {
                if (isStyleOwed)
                {
                    textWriter.Write(styleCodes);
                    isStyleOwed = false;
                }

                textWriter.Write(line);
                lineState = LineState.HasText;
            }
        }

        if (buffer.EndsWith('\r'))
        {
            lineState = LineState.WaitingForLf;
        }
    }

    /// <summary>
    /// Writes <paramref name="value"/>, formatted with <paramref name="format"/> and <paramref name="provider"/>.
    /// </summary>
    public void Write<T>(T value, string format = null, IFormatProvider provider = null) where T : ISpanFormattable
    {
        int length;
        while (!value.TryFormat(formatBuffer, out length, format, provider))
        {
            formatBuffer = new char[formatBuffer.Length * 2]; // Doubles in size until the value fits.
        }

        Write(formatBuffer.AsSpan(0, length));
    }

    /// <summary>
    /// Writes a line break.
    /// </summary>
    public void WriteLine()
    {
        // With colors enabled, every line ends in a "clean break", which aims to put the library in control of where
        // background colors end. Without it, they would be subject to the whims of the terminal when scrolling and
        // reflowing. It also makes ExtendBackgroundColorToEndOfLine possible, though that isn't its purpose.
        //
        // A "clean break" comprises:
        // 1) An ANSI reset, clearing all style attributes.
        // 2) The background attribute again, if ExtendBackgroundColorToEndOfLine calls for it.
        // 3) A space, moving the cursor to the next row if the text fills this one.
        // 4) An ANSI Erase in Line, filling the background from the cursor to the end of the row.
        // 5) Another ANSI reset, if the background attribute was set in step 2.
        // 6) A line break.
        //
        // As a side effect of step 3 writing a space, a line that ends exactly at the window's edge gets an empty row
        // after it. Many things were tried to avoid this, but to no avail. No ANSI command or terminal option can
        // help, and I invite anyone to come up with a solution that's as reliable and consistent as this one while
        // being free of side effects. Reading Console.WindowWidth was ruled out, as it's slow on Windows and can
        // change while writing. The silver lining is that the empty row prevents conhost's "exact wrap" bug
        // (microsoft/terminal#3088), where a resize joins a full line onto the next. Ironically, Windows Terminal
        // fixed the bug in 2023, removing the need for the workaround, but the "clean break" needs it for a different
        // purpose :D

        if (isColorEnabled)
        {
            textWriter.Write("\e[0m"); // Step 1: ANSI reset.

            if (isConsole) // Redirected output doesn't get the full "clean break".
            {
                var hasExtendedBackgroundCode = style.ExtendBackgroundColorToEndOfLine == true
                    && style.BackgroundColor.HasValue
                    && style.BackgroundColor.Value.backgroundCode != null; // A null here means the terminal's default color.

                if (hasExtendedBackgroundCode)
                {
                    textWriter.Write(style.BackgroundColor.Value.backgroundCode); // Step 2: Background attribute.
                }

                textWriter.Write(" \e[K"); // Steps 3 and 4: Space and ANSI Erase in Line.

                if (hasExtendedBackgroundCode)
                {
                    textWriter.Write("\e[0m"); // Step 5: ANSI reset.
                }
            }

            isStyleOwed = styleCodes.Length > 0; // The style is reinstated with the next text.
        }

        textWriter.WriteLine(); // Step 6: Line break.

        lineState = LineState.Empty;
    }

    /// <summary>
    /// Writes <paramref name="buffer"/>, followed by a line break.
    /// </summary>
    public void WriteLine(ReadOnlySpan<char> buffer)
    {
        Write(buffer);
        WriteLine();
    }

    /// <summary>
    /// Writes <paramref name="value"/>, formatted with <paramref name="format"/> and <paramref name="provider"/>, followed by a line break.
    /// </summary>
    public void WriteLine<T>(T value, string format = null, IFormatProvider provider = null) where T : ISpanFormattable
    {
        Write(value, format, provider);
        WriteLine();
    }

    enum LineState
    {
        Empty,
        HasText,
        WaitingForLf,
    }
}
