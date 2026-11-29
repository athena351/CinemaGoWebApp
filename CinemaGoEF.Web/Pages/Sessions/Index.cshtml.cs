using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Models.DTOs.SessionDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaGoEF.Web.Pages.Sessions;

public class Index : PageModel
{
    private readonly ISessionService _sessionService;

    public Index(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public ICollection<SessionDto> Sessions { get; set; } = new List<SessionDto>();

    public int? MovieId { get; set; }

    public async Task OnGetAsync(int? movieId)
    {
        MovieId = movieId;

        ICollection<SessionDto> allSessions = await _sessionService.GetAllSessions();

        if (movieId.HasValue)
        {
            Sessions = allSessions.Where(s => s.MovieId == movieId.Value).ToList();
        }
        else
        {
            Sessions = allSessions;
        }
    }
}