using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Models.DTOs.SessionDTOs;
using CinemaGoEF.Core.Models.DTOs.MovieDTOs;
using CinemaGoEF.Core.Models.Entities;
using CinemaGoEF.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace CinemaGoEF.Web.Pages.Sessions;

[Authorize(Roles = "Admin")]
public class Create : PageModel
{
    private readonly ISessionService _sessionService;
    private readonly IMovieService _movieService;
    private readonly IHallRepository _hallRepository;

    public Create(
        ISessionService sessionService,
        IMovieService movieService,
        IHallRepository hallRepository)
    {
        _sessionService = sessionService;
        _movieService = movieService;
        _hallRepository = hallRepository;
    }

    [BindProperty]
    public CreateSessionDto Input { get; set; } = new();

    public SelectList Movies { get; set; } = null!;
    public SelectList Halls { get; set; } = null!;

    public async Task OnGetAsync(int? movieId)
    {
        if (movieId.HasValue)
        {
            Input.MovieId = movieId.Value;
        }

        await LoadOptions();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadOptions();
            return Page();
        }

        try
        {
            await _sessionService.CreateSession(Input);

            TempData["Message"] = "Session created successfully.";

            return RedirectToPage("./Index", new { movieId = Input.MovieId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            await LoadOptions();
            return Page();
        }
    }

    private async Task LoadOptions()
    {
        var movies = await _movieService.GetAllMovies();
        var halls = await _hallRepository.GetAll();

        Movies = new SelectList(movies, "Id", "Title");
        Halls = new SelectList(halls, "Id", "Name");
    }
}
