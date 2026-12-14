using Kwerty.DviZe.Logging.Console.Templates;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Configuration;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using System;
using System.Linq;

namespace Kwerty.DviZe.Logging.Console;

public static class LoggingBuilderExtensions
{
    public static ILoggingBuilder AddDviZeConsole(this ILoggingBuilder loggingBuilder)
        => AddDviZeConsole<DefaultTemplate>(loggingBuilder, nameof(DviZeConsole<>), configure: null);

    public static ILoggingBuilder AddDviZeConsole(this ILoggingBuilder loggingBuilder, Action<DviZeConsoleBuilder<DefaultTemplate>> configure)
        => AddDviZeConsole(loggingBuilder, nameof(DviZeConsole<>), configure);

    public static ILoggingBuilder AddDviZeConsole<TTemplate>(this ILoggingBuilder loggingBuilder) where TTemplate : DviZeConsoleTemplate, new()
        => AddDviZeConsole<TTemplate>(loggingBuilder, nameof(DviZeConsole<>), configure: null);

    public static ILoggingBuilder AddDviZeConsole<TTemplate>(this ILoggingBuilder loggingBuilder, Action<DviZeConsoleBuilder<TTemplate>> configure) where TTemplate : DviZeConsoleTemplate, new()
        => AddDviZeConsole(loggingBuilder, nameof(DviZeConsole<>), configure);

    public static ILoggingBuilder AddDviZeConsole<TTemplate>(this ILoggingBuilder loggingBuilder, string name) where TTemplate : DviZeConsoleTemplate, new()
        => AddDviZeConsole<TTemplate>(loggingBuilder, name, configure: null);

    public static ILoggingBuilder AddDviZeConsole<TTemplate>(this ILoggingBuilder loggingBuilder, string name, Action<DviZeConsoleBuilder<TTemplate>> configure)
        where TTemplate : DviZeConsoleTemplate, new()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

        // Microsoft's formatter names are reserved, as ours would clash with theirs.
        if (string.Equals(name, ConsoleFormatterNames.Simple, StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, ConsoleFormatterNames.Json, StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, ConsoleFormatterNames.Systemd, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"The name '{name}' is reserved.", nameof(name));
        }

        if (loggingBuilder.Services.Any(descriptor => descriptor.ImplementationInstance is DviZeConsoleMarkerService marker
            && string.Equals(marker.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"A console named '{name}' already exists.");
        }

        loggingBuilder.Services.AddSingleton(new DviZeConsoleMarkerService(name)); // Tracks consoles by name.

        loggingBuilder.AddConfiguration();

        // DviZeConsoleConfigureOptions maps configuration by hand.
        // This is required for AOT support, as the built-in configuration binding relies on reflection.
        loggingBuilder.Services.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigureOptions<DviZeConsoleOptions<TTemplate>>, DviZeConsoleConfigureOptions<TTemplate>>());

        loggingBuilder.Services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<DviZeConsoleOptions<TTemplate>>, DviZeConsoleOptions<TTemplate>>());

        var optionsBuilder = loggingBuilder.Services.AddOptions<DviZeConsoleOptions<TTemplate>>(name);

        loggingBuilder.Services.AddSingleton<IOptionsChangeTokenSource<DviZeConsoleOptions<TTemplate>>>(svc =>
            new ConfigurationChangeTokenSource<DviZeConsoleOptions<TTemplate>>(name, svc.GetRequiredService<ILoggerProviderConfiguration<ConsoleLoggerProvider>>().Configuration));

        loggingBuilder.Services.AddSingleton<ConsoleFormatter>(svc =>
            new DviZeConsole<TTemplate>(name, svc.GetRequiredService<IOptionsMonitor<DviZeConsoleOptions<TTemplate>>>()));

        // Doesn't change the formatter if one has already been set.
        loggingBuilder.AddConsole(options => options.FormatterName ??= name);

        configure?.Invoke(new DviZeConsoleBuilder<TTemplate>(optionsBuilder));

        return loggingBuilder;
    }

    sealed record DviZeConsoleMarkerService(string Name);
}
