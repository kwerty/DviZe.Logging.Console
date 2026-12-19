using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace StylesExampleApp1;

public class ExampleBackgroundService(ILogger<ExampleBackgroundService> logger) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation(DemoEventIds.Rgb, "Orange, from its red, green and blue values.");
        logger.LogInformation(DemoEventIds.Palette, "Blue, from its index in the 256-color palette.");
        logger.LogInformation(DemoEventIds.Background, "Black on green.");
        logger.LogInformation(DemoEventIds.ExtendedBackground, "Black on green, to the end of the line.");
        logger.LogInformation(DemoEventIds.Swapped, "Cyan, swapped into the background.");
        logger.LogInformation(DemoEventIds.BoldOrIntense, "Bold or intense (no text color set).");
        logger.LogInformation(DemoEventIds.BoldOrIntenseColor, "Bold or intense (dark magenta text).");
        logger.LogInformation(DemoEventIds.Dim, "Dim.");
        logger.LogInformation(DemoEventIds.Italic, "Italic.");
        logger.LogInformation(DemoEventIds.Underline, "Underline.");
        logger.LogInformation(DemoEventIds.DoubleUnderline, "Double underline.");
        logger.LogInformation(DemoEventIds.CurlyUnderline, "Red curly underline.");
        logger.LogInformation(DemoEventIds.DottedUnderline, "Dotted underline.");
        logger.LogInformation(DemoEventIds.DashedUnderline, "Light blue dashed underline.");
        logger.LogInformation(DemoEventIds.Strikethrough, "Strikethrough.");
        logger.LogInformation(DemoEventIds.Overline, "Overline.");
        logger.LogInformation(DemoEventIds.Blink, "Blink.");
        logger.LogInformation(DemoEventIds.Hidden, "Hidden, so this line shows blank.");
        logger.LogInformation(DemoEventIds.Combined, "Yellow on purple, italic, overlined, with a green curly underline.");

        return Task.CompletedTask;
    }
}
