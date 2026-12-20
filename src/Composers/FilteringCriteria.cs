using Microsoft.Extensions.Logging;
using Roslyn.Utilities;
using System;

namespace Kwerty.DviZe.Logging.Console.Composers;

public sealed class FilteringCriteria
{
    LogStateCriterion logStateCriterion;

    FilteringCriteria()
    {
    }

    public string Category { get; private init; }

    public string Namespace { get; private init; }

    public bool MatchNamespaceExactly { get; private init; }

    public string ClassName { get; private init; }

    public EventId? EventId { get; private init; }

    public static FilteringCriteria FilterByCategory(string category)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(category, nameof(category));
        return new FilteringCriteria { Category = category };
    }

    public static FilteringCriteria FilterByNamespace(string namesp, bool matchNamespaceExactly = false)
    {
        ValidateNamespace(namesp, nameof(namesp));
        return new FilteringCriteria { Namespace = namesp, MatchNamespaceExactly = matchNamespaceExactly };
    }

    public static FilteringCriteria FilterByClassName(string className)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(className, nameof(className));
        return new FilteringCriteria { ClassName = className };
    }

    public static FilteringCriteria FilterByEventId(EventId eventId)
    {
        return new FilteringCriteria { EventId = eventId };
    }

    public static FilteringCriteria FilterByLogState<TLogState>()
    {
        return new FilteringCriteria { logStateCriterion = new LogStateCriterion<TLogState>() };
    }

    public static readonly FilteringCriteria None = new();

    internal bool Matches<TState>(in DviZeConsoleLogEntry<TState> logEntry)
    {
        if (Category != null)
        {
            if (!logEntry.Category.Equals(Category, StringComparison.Ordinal))
            {
                return false;
            }
        }

        if (Namespace != null)
        {
            if (logEntry.Namespace == null)
            {
                return false;
            }

            if (MatchNamespaceExactly)
            {
                if (!logEntry.Namespace.Equals(Namespace, StringComparison.Ordinal))
                {
                    return false;
                }
            }
            else
            {
                var isMatch = logEntry.Namespace.StartsWith(Namespace, StringComparison.Ordinal)
                    && (logEntry.Namespace.Length == Namespace.Length
                        || logEntry.Namespace[Namespace.Length] == '.');

                if (!isMatch)
                {
                    return false;
                }
            }
        }

        if (ClassName != null)
        {
            if (logEntry.ClassName == null)
            {
                return false;
            }

            if (!logEntry.ClassName.Equals(ClassName, StringComparison.Ordinal))
            {
                return false;
            }
        }

        if (EventId.HasValue)
        {
            if (logEntry.EventId != EventId.Value)
            {
                return false;
            }
        }

        if (logStateCriterion != null)
        {
            if (!logStateCriterion.Matches(in logEntry))
            {
                return false;
            }
        }

        return true;
    }

    static void ValidateNamespace(string namesp, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(namesp, paramName);

        foreach (var segment in namesp.Split('.'))
        {
            if (!UnicodeCharacterUtilities.IsValidIdentifier(segment))
            {
                throw new ArgumentOutOfRangeException(paramName);
            }
        }
    }

    abstract class LogStateCriterion
    {
        public abstract bool Matches<TState>(in DviZeConsoleLogEntry<TState> logEntry);
    }

    sealed class LogStateCriterion<TLogState> : LogStateCriterion
    {
        public override bool Matches<TState>(in DviZeConsoleLogEntry<TState> logEntry)
            => logEntry.TryGetState<TLogState>(out _);
    }
}
