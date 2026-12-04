using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Models.DTOs.MovieDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace CinemaGoEF.Web.Pages.Movies;

[Authorize(Roles = "Admin,SuperUser")]
public class Edit : PageModel
{
    private readonly IMovieService _movieService;

    public Edit(IMovieService movieService)
    {
        _movieService = movieService;
    }

    [BindProperty]
    public UpdateMovieDto Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        MovieDto? movie = await _movieService.GetMovieById(id);

        if (movie == null)
        {
            return NotFound();
        }

        Input = new UpdateMovieDto
        {
            Title = movie.Title,
            Director = movie.Director,
            Genre = movie.Genre,
            Duration = movie.Duration,
            AgeRating = movie.AgeRating
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        MovieDto? updatedMovie = await _movieService.UpdateMovie(id, Input);

        if (updatedMovie == null)
        {
            return NotFound();
        }

        return RedirectToPage("/Movies/Index");
    }
}