using CinemaGoEF.Application.Services.Interfaces;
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
        bool isRunning = true;

        while (isRunning)
        {
            ConsoleTheme.ShowTitle("Super User");

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[mediumpurple]Super User Menu[/]")
                    .HighlightStyle(ConsoleTheme.PrimaryStyle())
                    .AddChoices(
                        "View Users",
                        "Make User Admin",
                        "Remove Admin Role",
                        "Logout"));

            try
            {
                switch (choice)
                {
                    case "View Users":
                        await ViewUsers();
                        break;

                    case "Make User Admin":
                        await MakeUserAdmin();
                        break;

                    case "Remove Admin Role":
                        await RemoveAdminRole();
                        break;

                    case "Logout":
                        isRunning = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                ConsoleTheme.ShowError(ex.Message);
                ConsoleTheme.Pause();
            }
        }
    }

    private async Task ViewUsers()
    {
        ConsoleTheme.ShowTitle("Users");

        ICollection<UserDto> users = await _userService.GetAllUsers();

        if (!users.Any())
        {
            AnsiConsole.MarkupLine("[yellow]No users found.[/]");
            ConsoleTheme.Pause();
            return;
        }

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(ConsoleTheme.Primary);

        table.AddColumn("ID");
        table.AddColumn("Username");
        table.AddColumn("Email");
        table.AddColumn("Role");
        table.AddColumn("Balance");

        foreach (UserDto user in users)
        {
            table.AddRow(
                user.Id.ToString(),
                Markup.Escape(user.Username),
                Markup.Escape(user.Email),
                user.Role.ToString(),
                user.Balance.ToString("0.00"));
        }

        AnsiConsole.Write(table);
        ConsoleTheme.Pause();
    }

    private async Task MakeUserAdmin()
    {
        ConsoleTheme.ShowTitle("Make User Admin");

        int userId = AnsiConsole.Ask<int>("Enter user ID:");

        await _userService.MakeAdmin(userId);

        ConsoleTheme.ShowSuccess("User is now an Admin.");
        ConsoleTheme.Pause();
    }

    private async Task RemoveAdminRole()
    {
        ConsoleTheme.ShowTitle("Remove Admin Role");

        int userId = AnsiConsole.Ask<int>("Enter user ID:");

        await _userService.RemoveAdmin(userId);

        ConsoleTheme.ShowSuccess("Admin role has been removed.");
        ConsoleTheme.Pause();
    }
}