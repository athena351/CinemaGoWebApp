using Spectre.Console;

namespace CinemaGoEF.UI.Helpers;

public static class ConsoleTheme
{
    public static readonly Color Primary = Color.MediumPurple;
    public static readonly Color Success = Color.Green;
    public static readonly Color Error = Color.Red;
    public static readonly Color Warning = Color.Yellow;
    public static readonly Color Text = Color.White;
    public static readonly Color Secondary = Color.Grey;

    public static Style PrimaryStyle()
    {
        return new Style(Primary, decoration: Decoration.Bold);
    }

    public static void ShowTitle(string title)
    {
        AnsiConsole.Clear();

        AnsiConsole.Write(new FigletText(title).Centered().Color(Primary));

        AnsiConsole.WriteLine();

        AnsiConsole.Write(new Rule("[bold #F8A6C8]Your Cinema Experience[/]").RuleStyle("purple"));

        AnsiConsole.WriteLine();
    }

    public static void Pause()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");
        Console.ReadKey(true);
    }

    public static void ShowSuccess(string message)
    {
        AnsiConsole.MarkupLine($"[green]{Markup.Escape(message)}[/]");
    }

    public static void ShowError(string message)
    {
        AnsiConsole.MarkupLine($"[red]{Markup.Escape(message)}[/]");
    }
}