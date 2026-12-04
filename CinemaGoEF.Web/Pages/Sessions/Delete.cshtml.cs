using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Models.DTOs.SessionDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace CinemaGoEF.Web.Pages.Sessions;

[Authorize(Roles = "Admin")]
public class Delete : PageModel
{
    private readonly ISessionService _sessionService;

    public Delete(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public SessionDto Session { get; set; } = null!;

    public int? MovieId { get; set; }

    public async Task<IActionResult> OnGetAsync(int id, int? movieId)
    {
        Session = await _sessionService.GetSessionById(id);

        if (Session == null)
        {
            return NotFound();
        }

        MovieId = movieId;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, int? movieId)
    {
        try
        {
            await _sessionService.CancelSession(id);

            TempData["Message"] = "Session cancelled successfully.";

            return RedirectToPage("./Index", new { movieId });
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;

            return RedirectToPage("./Index", new { movieId });
        }
    }
}