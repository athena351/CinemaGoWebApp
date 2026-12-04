using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Models.DTOs.MovieDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace CinemaGoEF.Web.Pages.Movies;

[Authorize(Roles = "Admin,SuperUser")]
public class Delete : PageModel
{
    private readonly IMovieService _movieService;

    public Delete(IMovieService movieService)
    {
        _movieService = movieService;
    }

    public MovieDto? Movie { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Movie = await _movieService.GetMovieById(id);

        if (Movie == null)
        {
            return NotFound();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        bool deleted = await _movieService.DeleteMovie(id);

        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToPage("/Movies/Index");
    }
}