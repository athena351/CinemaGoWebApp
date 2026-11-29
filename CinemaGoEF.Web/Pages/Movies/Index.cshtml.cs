using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Models.DTOs.MovieDTOs;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaGoEF.Web.Pages.Movies;

public class Index : PageModel
{
    private readonly IMovieService _movieService;

    public Index(IMovieService movieService)
    {
        _movieService = movieService;
    }

    public ICollection<MovieDto> Movies { get; set; } = new List<MovieDto>();

    public async Task OnGetAsync()
    {
        Movies = await _movieService.GetAllMovies();
    }
}