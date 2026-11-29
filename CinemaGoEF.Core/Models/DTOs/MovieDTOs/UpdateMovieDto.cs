using System.ComponentModel.DataAnnotations;

namespace CinemaGoEF.Core.Models.DTOs.MovieDTOs;

public class UpdateMovieDto
{
    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Director is required.")]
    public string Director { get; set; } = string.Empty;

    [Required(ErrorMessage = "Genre is required.")]
    public string Genre { get; set; } = string.Empty;

    [Range(1, 500, ErrorMessage = "Duration must be between 1 and 500 minutes.")]
    public int Duration { get; set; }

    [Range(0, 21, ErrorMessage = "Age rating must be between 0 and 21.")]
    public int AgeRating { get; set; }
}