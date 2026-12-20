using Kwerty.DviZe.Logging.Console.Composers;
using Kwerty.DviZe.Logging.Console.Templates;
using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logging.Console;

public static class DviZeConsoleBuilderExtensions
{
    extension<TTemplate>(DviZeConsoleBuilder<TTemplate> builder) where TTemplate : IDefaultTemplate
    {
        public DviZeConsoleBuilder<TTemplate> StripNamespace(string namesp, bool matchNamespaceExactly = false)
            => builder.AddComposer(() => new StripNamespaceComposer<TTemplate>(namesp, matchNamespaceExactly));

        public DviZeConsoleBuilder<TTemplate> UseStyleForCategory(string category, DviZeConsoleStyle style)
            => builder.AddComposer(() => new StyleComposer<TTemplate>(style, FilteringCriteria.FilterByCategory(category)));

        public DviZeConsoleBuilder<TTemplate> UseStyleForNamespace(string namesp, DviZeConsoleStyle style)
            => builder.AddComposer(() => new StyleComposer<TTemplate>(style, FilteringCriteria.FilterByNamespace(namesp)));

        public DviZeConsoleBuilder<TTemplate> UseStyleForNamespace(string namesp, bool matchNamespaceExactly, DviZeConsoleStyle style)
            => builder.AddComposer(() => new StyleComposer<TTemplate>(style, FilteringCriteria.FilterByNamespace(namesp, matchNamespaceExactly)));

        public DviZeConsoleBuilder<TTemplate> UseStyleForClass(string className, DviZeConsoleStyle style)
            => builder.AddComposer(() => new StyleComposer<TTemplate>(style, FilteringCriteria.FilterByClassName(className)));

        public DviZeConsoleBuilder<TTemplate> UseStyleForEventId(EventId eventId, DviZeConsoleStyle style)
            => builder.AddComposer(() => new StyleComposer<TTemplate>(style, FilteringCriteria.FilterByEventId(eventId)));

        public DviZeConsoleBuilder<TTemplate> UseStyleForLogState<TLogState>(DviZeConsoleStyle style)
            => builder.AddComposer(() => new StyleComposer<TTemplate>(style, FilteringCriteria.FilterByLogState<TLogState>()));
    }
}
