using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Models.DTOs.SessionDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace CinemaGoEF.Web.Pages.Sessions;

[Authorize(Roles = "Admin")]
public class Edit : PageModel
{
    private readonly ISessionService _sessionService;

    public Edit(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [BindProperty]
    public UpdateSessionDto Input { get; set; } = new();

    public int SessionId { get; set; }

    public int? MovieId { get; set; }

    public async Task<IActionResult> OnGetAsync(int id, int? movieId)
    {
        var session = await _sessionService.GetSessionById(id);

        if (session == null)
        {
            return NotFound();
        }

        if (session.Status.ToString() != "Active")
        {
            return BadRequest("Cancelled sessions cannot be edited.");
        }

        if (session.StartTime <= DateTime.Now)
        {
            return BadRequest("Sessions that have already started cannot be edited.");
        }

        SessionId = id;
        MovieId = movieId;

        Input = new UpdateSessionDto
        {
            StartTime = session.StartTime,
            StandardPrice = session.StandardPrice,
            VipPrice = session.VipPrice
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, int? movieId)
    {
        SessionId = id;
        MovieId = movieId;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var updatedSession = await _sessionService.UpdateSession(id, Input);

            if (updatedSession == null)
            {
                return NotFound();
            }

            TempData["Message"] = "Session updated successfully.";

            return RedirectToPage("./Index", new { movieId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }
}
