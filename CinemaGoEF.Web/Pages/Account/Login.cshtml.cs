using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Enums;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaGoEF.Web.Pages.Account;

public class LoginModel : PageModel
{
    private readonly IUserService _userService;

    public LoginModel(IUserService userService)
    {
        _userService = userService;
    }

    [BindProperty]
    [Required]
    public string Username { get; set; } = string.Empty;

    [BindProperty]
    [Required]
    public string Password { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToRolePage();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var user = await _userService.Login(Username, Password);

            if (user == null)
            {
                ErrorMessage = "Invalid username or password.";
                return Page();
            }

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            ClaimsIdentity identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToRolePage(user.Role);
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }

    private IActionResult RedirectToRolePage(USER_ROLE? role = null)
    {
        if (role == null)
        {
            if (User.IsInRole(USER_ROLE.SuperUser.ToString()))
                return RedirectToPage("/SuperAdmin/Dashboard");

            if (User.IsInRole(USER_ROLE.Admin.ToString()))
                return RedirectToPage("/Admin/Dashboard");

            return RedirectToPage("/Customer/Dashboard");
        }

        switch (role)
        {
            case USER_ROLE.SuperUser:
                return RedirectToPage("/SuperAdmin/Dashboard");

            case USER_ROLE.Admin:
                return RedirectToPage("/Admin/Dashboard");

            default:
                return RedirectToPage("/Customer/Dashboard");
        }
    }
}
