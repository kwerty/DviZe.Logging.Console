using Kwerty.DviZe.Logging.Console;
using Kwerty.DviZe.Logging.Console.Templates;

namespace CustomComposerExampleApp1;

public class HideZeroEventIdComposer : DviZeConsoleComposer, IDviZeConsoleComposer<IDefaultTemplate>
{
    public void Compose<TState>(in DviZeConsoleLogEntry<TState> logEntry, IDefaultTemplate template)
    {
        if (logEntry.EventId.Id == 0)
        {
            template.EventId.Value = null;
        }
    }
}
