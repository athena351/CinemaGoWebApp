using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Models.DTOs.MovieDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace CinemaGoEF.Web.Pages.Movies;

[Authorize(Roles = "Admin,SuperUser")]
public class Create : PageModel
{
    private readonly IMovieService _movieService;

    public Create(IMovieService movieService)
    {
        _movieService = movieService;
    }

    [BindProperty]
    public CreateMovieDto Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _movieService.AddMovie(Input);

        return RedirectToPage("/Movies/Index");
    }
}