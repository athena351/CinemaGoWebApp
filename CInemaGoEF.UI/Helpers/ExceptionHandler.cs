using CinemaGoEF.Core.Exceptions;
using Spectre.Console;

namespace CinemaGoEF.UI.Helpers;

public class ExceptionHandler
{
    public Task Handle(Exception exception)
    {
        AnsiConsole.WriteLine();

        if (exception is CinemaGoException)
        {
            AnsiConsole.Write(
                new Panel(Markup.Escape(exception.Message))
                    .Header("[bold red]CINEMA ERROR[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderStyle(new Style(ConsoleTheme.Error))
                    .Padding(1, 1));
        }
        else
        {
            AnsiConsole.Write(new Panel("[red]An unexpected error occurred.[/]\n\n" + Markup.Escape(exception.Message))
                    .Header("[bold red]ERROR[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderStyle(new Style(ConsoleTheme.Error))
                    .Padding(1, 1));
        }

        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");

        Console.ReadKey(true);

        return Task.CompletedTask;
    }
}