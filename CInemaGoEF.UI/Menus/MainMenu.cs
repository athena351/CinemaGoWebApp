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

    public MainMenu(
        IUserService userService,
        CustomerMenu customerMenu,
        AdminMenu adminMenu,
        SuperUserMenu superUserMenu)
    {
        _userService = userService;
        _customerMenu = customerMenu;
        _adminMenu = adminMenu;
        _superUserMenu = superUserMenu;
    }

    public async Task Show()
    {
        bool isRunning = true;

        while (isRunning)
        {
            ConsoleTheme.ShowTitle("CinemaGo");

            string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                    .Title("[mediumpurple]Welcome to CinemaGo![/]")
                    .HighlightStyle(ConsoleTheme.PrimaryStyle())
                    .AddChoices("Login", "Register", "Exit"));

            try
            {
                switch (choice)
                {
                    case "Login":
                        await Login();
                        break;

                    case "Register":
                        await Register();
                        break;

                    case "Exit":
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

    private async Task Login()
    {
        ConsoleTheme.ShowTitle("Login");

        string username = AnsiConsole.Ask<string>("Username:");

        string password = AnsiConsole.Prompt(new TextPrompt<string>("Password:").Secret());

        UserDto? user = await _userService.Login(username, password);

        if (user == null)
        {
            ConsoleTheme.ShowError("Invalid username or password.");
            ConsoleTheme.Pause();
            return;
        }

        ConsoleTheme.ShowSuccess($"Welcome, {user.Username}!");

        switch (user.Role)
        {
            case USER_ROLE.SuperUser:
                await _superUserMenu.Show();
                break;

            case USER_ROLE.Admin:
                await _adminMenu.Show();
                break;

            case USER_ROLE.Customer:
                await _customerMenu.Show(user);
                break;
        }
    }

    private async Task Register()
    {
        ConsoleTheme.ShowTitle("Register");

        string username = AnsiConsole.Ask<string>("Username:");
        string email = AnsiConsole.Ask<string>("Email:");

        string password = AnsiConsole.Prompt(new TextPrompt<string>("Password:").Secret());

        CreateUserDto user = new CreateUserDto
        {
            Username = username,
            Email = email,
            Password = password,
            Balance = 0
        };

        await _userService.Register(user);

        ConsoleTheme.ShowSuccess("Registration code has been sent to your email.");

        string code = AnsiConsole.Ask<string>("Enter verification code:");

        await _userService.VerifyRegistration(email, code);

        ConsoleTheme.ShowSuccess("Your account has been successfully verified!");

        ConsoleTheme.Pause();
    }
}