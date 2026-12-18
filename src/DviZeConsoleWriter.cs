using Microsoft.Extensions.Logging.Console;
using System;
using System.IO;

namespace Kwerty.DviZe.Logging.Console;

public sealed class DviZeConsoleTemplateWritingContext
{
    TextWriter textWriter;
    DviZeConsoleOptions options;
    int pos;
    char[] formatBuffer = new char[32]; // Scratch space for formatting values.

    internal DviZeConsoleTemplateWritingContext()
    {
    }

    public void Reset(TextWriter textWriter, DviZeConsoleOptions options)
    {
        this.textWriter = textWriter;
        this.options = options;
        pos = 0;
    }

    public void Write(ReadOnlySpan<char> buffer)
    {
        textWriter.Write(buffer);
        pos += buffer.Length;
    }

    public void Write(char value)
    {
        textWriter.Write(value);
        pos += 1;
    }

    public void Write<T>(T value, string format = null, IFormatProvider provider = null) where T : ISpanFormattable
    {
        int length;
        while (!value.TryFormat(formatBuffer, out length, format, provider))
        {
            formatBuffer = new char[formatBuffer.Length * 2]; // Doubles in size until the value fits.
        }

        Write(formatBuffer.AsSpan(0, length));
    }

    public void WriteLine()
    {
        if (pos > 0)
        {
            if (!System.Console.IsOutputRedirected)
            {
                var width = System.Console.WindowWidth;

                if (pos < width)
                {
                    // Fill background color to the end of the line.
                    if (options.EffectiveColorBehavior == LoggerColorBehavior.Enabled)
                    {
                        textWriter.Write(DviZeConsoleColor.backgroundFillCode);
                    }
                }
                else if (pos == width
                    && options.UseExactWrapWorkaround
                    && !string.IsNullOrEmpty(options.ExactWrapWorkaroundText))
                {
                    textWriter.Write(options.ExactWrapWorkaroundText);
                }
            }

            textWriter.WriteLine();
            pos = 0;
        }
    }

    public void WriteLine(ReadOnlySpan<char> buffer)
    {
        textWriter.Write(buffer);
        pos += buffer.Length;
        WriteLine();
    }

    public void WriteAnsiCodes(ReadOnlySpan<char> buffer)
    {
        textWriter.Write(buffer);
    }
}
