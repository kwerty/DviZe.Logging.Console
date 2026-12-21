namespace Kwerty.DviZe.Logging.Console.Templates.Components;

/// <summary>
/// Base class for a component with a single value, generally read from the log entry, that is replaceable by composers.
/// </summary>
public abstract class ValueComponentBase<T> : DviZeConsoleTemplate
{
    T value;
    bool isResolved;

    public override void Reset(DviZeConsoleOptions options)
    {
        base.Reset(options);
        value = default;
        isResolved = false;
    }

    public bool HasValue<TState>(in DviZeConsoleLogEntry<TState> logEntry)
    {
        return GetEffectiveValue(in logEntry) != null;
    }

    protected void SetValue(T value)
    {
        this.value = value;
        isResolved = true;
    }

    public T GetEffectiveValue<TState>(in DviZeConsoleLogEntry<TState> logEntry)
    {
        if (!isResolved)
        {
            value = GetDefaultValue(in logEntry);
            isResolved = true;
        }

        return value;
    }

    protected abstract T GetDefaultValue<TState>(in DviZeConsoleLogEntry<TState> logEntry);
}
