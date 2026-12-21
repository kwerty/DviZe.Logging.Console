using Kwerty.DviZe.Logging.Console;
using Kwerty.DviZe.Logging.Console.Templates.Components;

namespace AdvancedUsageExampleApp1;

/// <summary>
/// This component writes the category padded to a fixed width.
/// </summary>
public class PaddedCategoryField : ValueComponentBase<string>, ICategoryComponent
{
    string ICategoryComponent.Value
    {
        set => SetValue(value);
    }

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        var category = GetEffectiveValue(in logEntry) ?? string.Empty;
        writer.Write(category);

        // Pads the category with spaces on the right to a total length of 10 characters. It works
        // because this app's categories are all ASCII, where every character is one column wide.
        for (var i = category.Length; i < 10; i++)
        {
            writer.Write(' ');
        }
    }

    protected override string GetDefaultValue<TState>(in DviZeConsoleLogEntry<TState> logEntry)
        => logEntry.Category;
}
