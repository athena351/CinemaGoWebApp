using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Models.DTOs.SessionDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace CinemaGoEF.Web.Pages.Sessions;

[AllowAnonymous]
public class Index : PageModel
{
    private readonly ISessionService _sessionService;

    public Index(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public ICollection<SessionDto> Sessions { get; set; } = new List<SessionDto>();

    public int? MovieId { get; set; }

    [TempData]
    public string? Message { get; set; }

    public async Task OnGetAsync(int? movieId)
    {
        MovieId = movieId;

        ICollection<SessionDto> allSessions =
            await _sessionService.GetAllSessions();

        if (movieId.HasValue)
        {
            Sessions = allSessions
                .Where(s => s.MovieId == movieId.Value)
                .OrderBy(s => s.StartTime)
                .ToList();
        }
        else
        {
            Sessions = allSessions
                .OrderBy(s => s.StartTime)
                .ToList();
        }
    }

    public async Task<IActionResult> OnPostCancelAsync(int id, int? movieId)
    {
        if (!User.IsInRole("Admin"))
        {
            return Forbid();
        }

        await _sessionService.CancelSession(id);

        Message = "Session was cancelled successfully.";

        return RedirectToPage("./Index", new { movieId });
    }
}