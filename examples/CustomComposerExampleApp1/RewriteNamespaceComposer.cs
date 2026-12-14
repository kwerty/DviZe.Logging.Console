using Kwerty.DviZe.Logging.Console;
using Kwerty.DviZe.Logging.Console.Composers;
using Kwerty.DviZe.Logging.Console.Templates;

namespace CustomComposerExampleApp1;

public class RewriteNamespaceComposer(string namesp, string text)
    : FilteredComposerBase<IDefaultTemplate>(FilteringCriteria.FilterByNamespace(namesp))
{
    protected override void ComposeCore<TState>(in DviZeConsoleLogEntry<TState> logEntry, IDefaultTemplate template)
    {
        template.Category.Value = text;
    }
}
