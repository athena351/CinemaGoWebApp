using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Enums;
using CinemaGoEF.Core.Models.DTOs.UserDTOs;
using CinemaGoEF.UI.Helpers;
using Spectre.Console;

namespace CinemaGoEF.UI.Menus;

public class MainMenu
{
    private readonly IUserService _userService;
    private readonly CustomerMenu _customerMenu;
    private readonly AdminMenu _adminMenu;
    private readonly SuperUserMenu _superUserMenu;
    private readonly ExceptionHandler _exceptionHandler;

    public MainMenu(
        IUserService userService,
        CustomerMenu customerMenu,
        AdminMenu adminMenu,
        SuperUserMenu superUserMenu,
        ExceptionHandler exceptionHandler)
    {
        _userService = userService;
        _customerMenu = customerMenu;
        _adminMenu = adminMenu;
        _superUserMenu = superUserMenu;
        _exceptionHandler = exceptionHandler;
    }

    public async Task Show()
    {
        while (true)
        {
            try
            {
                ConsoleTheme.ShowTitle("CinemaGo");

                string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                        .Title("[bold white]What would you like to do?[/]")
                        .PageSize(5)
                        .HighlightStyle(ConsoleTheme.PrimaryStyle())
                        .AddChoices("Login", "Register", "Exit"));

                switch (choice)
                {
                    case "Login":
                        await Login();
                        break;

                    case "Register":
                        await Register();
                        break;

                    case "Exit":
                        AnsiConsole.Clear();

                        AnsiConsole.Write(new Panel("[bold purple]Thank you for using CinemaGo![/]")
                                .Border(BoxBorder.Rounded)
                                .BorderStyle(new Style(ConsoleTheme.Primary))
                                .Padding(1, 1));

                        return;
                }
            }
            catch (Exception exception)
            {
                await _exceptionHandler.Handle(exception);
            }
        }
    }

    private async Task Register()
    {
        ConsoleTheme.ShowTitle("Register");

        string username = AnsiConsole.Ask<string>("[bold white]Username:[/]");

        string email = AnsiConsole.Ask<string>("[bold white]Email:[/]");

        string password = AnsiConsole.Prompt(new TextPrompt<string>("[bold white]Password:[/]")
                .PromptStyle("purple")
                .Secret());

        CreateUserDto userDto = new CreateUserDto
        {
            Username = username,
            Email = email,
            Password = password,
            Balance = 0
        };

        await _userService.Register(userDto);

        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine("[green]✔ Verification code has been sent to your email.[/]");

        AnsiConsole.WriteLine();

        string code = AnsiConsole.Ask<string>("[bold white]Enter verification code:[/]");

        await _userService.VerifyRegistration(email, code);

        AnsiConsole.WriteLine();

        AnsiConsole.Write(new Panel("[bold green]✔ Registration Successful![/]")
                .Border(BoxBorder.Rounded)
                .BorderStyle(new Style(ConsoleTheme.Success))
                .Padding(1, 1));

        ConsoleTheme.Pause();
    }

    private async Task Login()
    {
        ConsoleTheme.ShowTitle("Login");

        string username = AnsiConsole.Ask<string>("[bold white]Username:[/]");

        string password = AnsiConsole.Prompt(new TextPrompt<string>("[bold white]Password:[/]")
                .PromptStyle("purple")
                .Secret());

        UserDto? user = await _userService.Login(username, password);

        if (user == null)
        {
            AnsiConsole.MarkupLine("[red]Invalid username or password.[/]");
            ConsoleTheme.Pause();
            return;
        }

        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine($"[bold purple]Welcome, {Markup.Escape(user.Username)}![/]");

        await Task.Delay(700);

        if (user.Role == USER_ROLE.SuperUser)
        {
            await _superUserMenu.Show();
        }
        else if (user.Role == USER_ROLE.Admin)
        {
            await _adminMenu.Show();
        }
        else
        {
            await _customerMenu.Show(user);
        }
    }
}
