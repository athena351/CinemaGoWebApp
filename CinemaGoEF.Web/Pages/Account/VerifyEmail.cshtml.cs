using System.ComponentModel.DataAnnotations;
using CinemaGoEF.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaGoEF.Web.Pages.Account;

public class VerifyEmailModel : PageModel
{
    private readonly IUserService _userService;

    public VerifyEmailModel(IUserService userService)
    {
        _userService = userService;
    }

    [BindProperty]
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Verification code is required.")]
    [StringLength(4, MinimumLength = 4,
        ErrorMessage = "Code must contain exactly 4 digits.")]
    [RegularExpression(@"^\d{4}$",
        ErrorMessage = "Code must contain only digits.")]
    public string VerificationCode { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public void OnGet(string? email)
    {
        Email = email ?? string.Empty;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await _userService.VerifyRegistration(Email, VerificationCode);

            TempData["SuccessMessage"] =
                "Your email has been verified successfully. You can now login.";

            return RedirectToPage("/Account/Login");
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }
}