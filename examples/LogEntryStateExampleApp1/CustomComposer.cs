using Kwerty.DviZe.Logging.Console;
using Kwerty.DviZe.Logging.Console.Templates;
using System.Collections.Generic;

namespace LogEntryStateExampleApp1;

public class CustomComposer : DviZeConsoleComposer, IDviZeConsoleComposer<IDefaultTemplate>
{
    public void Compose<TState>(in DviZeConsoleLogEntry<TState> logEntry, IDefaultTemplate template)
    {
        // Extracting structured logging key/value pairs and displaying them in the scope block.

        if (logEntry.TryGetState<IReadOnlyList<KeyValuePair<string, object>>>(out var keyValuePairs))
        {
            foreach (var item in keyValuePairs)
            {
                if (item.Key != "{OriginalFormat}")
                {
                    template.Scope.AddItem($"{item.Key}: {item.Value}");
                }
            }
        }

        // Extracting data from log entry TState and displaying it in the scope block.

        if (logEntry.TryGetState<CustomLogState>(out var customLogState))
        {
            template.Scope.AddItem($"Some value: {customLogState.SomeValue}");
            template.Scope.AddItem($"Some other value: {customLogState.SomeOtherValue}");
        }

        // Redacting sensitive information.

        if (logEntry.TryGetState<SensitiveLogState>(out var sensitiveLogState)
            && sensitiveLogState.ContainsSensitiveMaterial)
        {
            template.Style.BackgroundColor = DviZeConsoleColor.DarkGray;
            template.Message.Value = "[Redacted]";
        }
    }
}
