namespace Kwerty.DviZe.Logging.Console.Templates.Components;

public sealed class DefaultCategoryField : ValueComponentBase<string>, ICategoryComponent
{
    string ICategoryComponent.Value
    {
        set => SetValue(value);
    }

    public override void Write<TState>(in DviZeConsoleLogEntry<TState> logEntry, DviZeConsoleWriter writer)
    {
        var category = GetEffectiveValue(in logEntry);
        if (category != null)
        {
            writer.Write(category);
        }
    }

    protected override string GetDefaultValue<TState>(in DviZeConsoleLogEntry<TState> logEntry)
        => logEntry.Category;
}
