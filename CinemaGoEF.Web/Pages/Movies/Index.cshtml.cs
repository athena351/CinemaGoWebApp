using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Models.DTOs.MovieDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace CinemaGoEF.Web.Pages.Movies;

[AllowAnonymous]
public class Index : PageModel
{
    private readonly IMovieService _movieService;

    public Index(IMovieService movieService)
    {
        _movieService = movieService;
    }

    public ICollection<MovieDto> Movies { get; set; } = new List<MovieDto>();

    public List<string> Genres { get; set; } = new List<string>();

    public List<int> AgeRatings { get; set; } = new List<int>();

    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Genre { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? MaxDuration { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? AgeRating { get; set; }

    public async Task OnGetAsync()
    {
        Movies = await _movieService.GetAllMovies();

        Genres = Movies
            .Select(m => m.Genre)
            .Where(g => !string.IsNullOrWhiteSpace(g))
            .Distinct()
            .OrderBy(g => g)
            .ToList();

        AgeRatings = Movies
            .Select(m => m.AgeRating)
            .Distinct()
            .OrderBy(a => a)
            .ToList();
    }
}