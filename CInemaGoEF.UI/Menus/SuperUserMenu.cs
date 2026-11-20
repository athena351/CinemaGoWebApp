using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Enums;
using CinemaGoEF.Core.Models.DTOs.UserDTOs;
using CinemaGoEF.UI.Helpers;
using Spectre.Console;

namespace CinemaGoEF.UI.Menus;

public class SuperUserMenu
{
    private readonly IUserService _userService;

    public SuperUserMenu(IUserService userService)
    {
        _userService = userService;
    }

    public async Task Show()
    {
        while (true)
        {
            try
            {
                ConsoleTheme.ShowTitle("CinemaGo");

                AnsiConsole.Write(new Panel("[bold white]SuperUser Control Panel[/]\n" + "[grey]Manage users and administrator roles.[/]")
                        .Border(BoxBorder.Rounded)
                        .BorderStyle(new Style(ConsoleTheme.Primary))
                        .Padding(2, 1));

                AnsiConsole.WriteLine();

                string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                        .Title("[bold #D8B4FE]SuperUser Menu[/]")
                        .PageSize(8)
                        .HighlightStyle(ConsoleTheme.PrimaryStyle())
                        .AddChoices(
                            "View Users",
                            "Make User Admin",
                            "Remove Admin Role",
                            "Logout"));

                switch (choice)
                {
                    case "View Users":
                        await ViewUsers();
                        break;

                    case "Make User Admin":
                        await MakeUserAdmin();
                        break;

                    case "Remove Admin Role":
                        await RemoveAdmin();
                        break;

                    case "Logout":
                        return;
                }
            }
            catch (Exception exception)
            {
                ConsoleTheme.ShowError(exception.Message);
                ConsoleTheme.Pause();
            }
        }
    }

    private async Task ViewUsers()
    {
        ConsoleTheme.ShowTitle("Users");

        ICollection<UserDto> users = await _userService.GetAllUsers();

        if (users.Count == 0)
        {
            AnsiConsole.Write(new Panel("[yellow]There are no users.[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderStyle(new Style(ConsoleTheme.Warning)));

            ConsoleTheme.Pause();
            return;
        }

        Table table = new Table().Border(TableBorder.Rounded).BorderStyle(new Style(ConsoleTheme.Primary));

        table.ShowRowSeparators = true;

        table.AddColumn("[bold #D8B4FE]ID[/]");
        table.AddColumn("[bold #D8B4FE]Username[/]");
        table.AddColumn("[bold #D8B4FE]Email[/]");
        table.AddColumn("[bold #D8B4FE]Role[/]");
        table.AddColumn("[bold #D8B4FE]Balance[/]");

        foreach (UserDto user in users)
        {
            string role;

            if (user.Role == USER_ROLE.SuperUser)
            {
                role = "[bold #67E8F9]SuperUser[/]";
            }
            else if (user.Role == USER_ROLE.Admin)
            {
                role = "[bold #A78BFA]Admin[/]";
            }
            else
            {
                role = "[bold #F472B6]Customer[/]";
            }

            table.AddRow(
                user.Id.ToString(),
                Markup.Escape(user.Username),
                Markup.Escape(user.Email),
                role,
                user.Balance.ToString("0.00") + " GEL");
        }

        AnsiConsole.Write(table);

        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine($"[grey]Total users: {users.Count}[/]");

        ConsoleTheme.Pause();
    }

    private async Task MakeUserAdmin()
    {
        ConsoleTheme.ShowTitle("Make User Admin");

        ICollection<UserDto> users = await _userService.GetAllUsers();

        List<UserDto> selectableUsers = users.Where(user => user.Role == USER_ROLE.Customer).ToList();

        if (selectableUsers.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no customers available.[/]");
            ConsoleTheme.Pause();
            return;
        }

        List<string> choices = new List<string>();

        foreach (UserDto user in selectableUsers)
        {
            choices.Add($"{user.Username} | {user.Email} | ID: {user.Id}");
        }

        string selectedChoice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold white]Choose a user:[/]")
                .PageSize(8)
                .HighlightStyle(ConsoleTheme.PrimaryStyle())
                .AddChoices(choices));

        int selectedIndex = choices.IndexOf(selectedChoice);

        UserDto selectedUser = selectableUsers[selectedIndex];

        bool confirm = AnsiConsole.Confirm($"[bold]Make {Markup.Escape(selectedUser.Username)} an Admin?[/]");

        if (!confirm)
        {
            return;
        }

        await _userService.MakeAdmin(selectedUser.Id);

        AnsiConsole.WriteLine();

        AnsiConsole.Write(new Panel($"[bold white]User:[/] {Markup.Escape(selectedUser.Username)}\n\n" + "[grey]The user is now an Admin.[/]")
                .Header("[bold green]ADMIN ROLE ASSIGNED[/]")
                .Border(BoxBorder.Rounded)
                .BorderStyle(new Style(ConsoleTheme.Success))
                .Padding(2, 1));

        ConsoleTheme.Pause();
    }

    private async Task RemoveAdmin()
    {
        ConsoleTheme.ShowTitle("Remove Admin Role");

        ICollection<UserDto> users = await _userService.GetAllUsers();

        List<UserDto> admins = users.Where(user => user.Role == USER_ROLE.Admin).ToList();

        if (admins.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no Admin users.[/]");
            ConsoleTheme.Pause();
            return;
        }

        List<string> choices = new List<string>();

        foreach (UserDto user in admins)
        {
            choices.Add($"{user.Username} | {user.Email} | ID: {user.Id}");
        }

        string selectedChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[bold white]Choose an Admin:[/]")
                .PageSize(8)
                .HighlightStyle(ConsoleTheme.PrimaryStyle())
                .AddChoices(choices));

        int selectedIndex = choices.IndexOf(selectedChoice);

        UserDto selectedUser = admins[selectedIndex];

        bool confirm = AnsiConsole.Confirm($"[bold red]Remove Admin role from {Markup.Escape(selectedUser.Username)}?[/]");

        if (!confirm)
        {
            return;
        }

        await _userService.RemoveAdmin(selectedUser.Id);

        AnsiConsole.WriteLine();

        AnsiConsole.Write(new Panel($"[bold white]User:[/] {Markup.Escape(selectedUser.Username)}\n\n" + "[grey]The Admin role has been removed.[/]")
                .Header("[bold green]ADMIN ROLE REMOVED[/]")
                .Border(BoxBorder.Rounded)
                .BorderStyle(new Style(ConsoleTheme.Success))
                .Padding(2, 1));

        ConsoleTheme.Pause();
    }
}
