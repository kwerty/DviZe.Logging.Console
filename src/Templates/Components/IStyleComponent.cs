namespace Kwerty.DviZe.Logging.Console.Templates.Components;

public interface IStyleComponent : IDviZeConsoleTemplate
{
    DviZeConsoleColor ForegroundColor { set; }

    DviZeConsoleColor BackgroundColor { set; }

    bool ExtendBackgroundColorToEndOfLine { set; }

    bool SwapForegroundAndBackgroundColors { set; }

    bool BoldOrIntense { set; }

    bool Dim { set; }

    bool Italic { set; }

    DviZeConsoleUnderlineStyle UnderlineStyle { set; }

    DviZeConsoleColor UnderlineColor { set; }

    bool Strikethrough { set; }

    bool Overline { set; }

    bool Blink { set; }

    bool Hidden { set; }
}
