using System;
using System.Collections.Concurrent;
using System.Reflection.Metadata;

namespace Kwerty.DviZe.Logging.Console;

internal sealed class DviZeConsoleNamespaceResolver
{
    static readonly ConcurrentDictionary<string, (string Namespace, string ClassName)> cache = [];
    bool loggerCategoriesAreUnbounded;
    (string Namespace, string ClassName)? result;

    public void Reset(DviZeConsoleOptions options)
    {
        loggerCategoriesAreUnbounded = options.LoggerCategoriesAreUnbounded;
        result = null;
    }

    public (string Namespace, string ClassName) Resolve(string category)
    {
        if (!result.HasValue)
        {
            result = loggerCategoriesAreUnbounded
                ? ResolveCore(category)
                : cache.GetOrAdd(category, ResolveCore);
        }

        return result.Value;
    }

    static (string Namespace, string ClassName) ResolveCore(string category)
    {
        if (!TypeName.TryParse(category.AsSpan(), out var typeName))
        {
            return default;
        }

        var top = typeName;
        while (top.IsNested)
        {
            top = top.DeclaringType;
        }

        if (string.IsNullOrEmpty(top.Namespace))
        {
            return (null, typeName.Name);
        }

        return (top.Namespace, typeName.Name);
    }
}
