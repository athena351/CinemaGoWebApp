using CinemaGoEF.Core.Models.Entities;
using CinemaGoEF.Infrastructure.Data;
using CinemaGoEF.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Assert = Xunit.Assert;

namespace CinemaGoEF.Tests.RepositoryTests;

public class MovieRepositoryTests
{
    private CinemaGoDbContext CreateContext()
    {
        DbContextOptions<CinemaGoDbContext> options = new DbContextOptionsBuilder<CinemaGoDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new CinemaGoDbContext(options);
    }

    private Movie CreateMovie()
    {
        return new Movie
        {
            Title = "Inception",
            Director = "Christopher Nolan",
            Genre = "Sci-Fi",
            Duration = 148,
            AgeRating = 13
        };
    }

    [Fact]
    public async Task GetAllMovie_ReturnsAllMovies()
    {
        using CinemaGoDbContext context = CreateContext();
        MovieRepository repository = new MovieRepository(context);

        context.Movies.Add(CreateMovie());
        context.Movies.Add(new Movie
        {
            Title = "Interstellar",
            Director = "Christopher Nolan",
            Genre = "Sci-Fi",
            Duration = 169,
            AgeRating = 13
        });

        await context.SaveChangesAsync();

        ICollection<Movie> movies = await repository.GetAllMovie();

        Assert.Equal(2, movies.Count);
    }

    [Fact]
    public async Task GetMovieById_ReturnsCorrectMovie()
    {
        using CinemaGoDbContext context = CreateContext();

        Movie movie = CreateMovie();
        context.Movies.Add(movie);
        await context.SaveChangesAsync();

        MovieRepository repository = new MovieRepository(context);

        Movie? result = await repository.GetMovieById(movie.Id);

        Assert.NotNull(result);
        Assert.Equal(movie.Title, result.Title);
        Assert.Equal(movie.Director, result.Director);
    }

    [Fact]
    public async Task GetMovieById_ReturnsNullWhenMovieDoesNotExist()
    {
        using CinemaGoDbContext context = CreateContext();
        MovieRepository repository = new MovieRepository(context);

        Movie? result = await repository.GetMovieById(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddMovie_AddsMovieToDatabase()
    {
        using CinemaGoDbContext context = CreateContext();
        MovieRepository repository = new MovieRepository(context);

        Movie movie = CreateMovie();

        await repository.AddMovie(movie);
        await context.SaveChangesAsync();

        Movie? result = await context.Movies.FirstOrDefaultAsync(m => m.Title == movie.Title);

        Assert.NotNull(result);
        Assert.Equal(movie.Director, result.Director);
    }

    [Fact]
    public async Task UpdateMovie_UpdatesMovieData()
    {
        using CinemaGoDbContext context = CreateContext();

        Movie movie = CreateMovie();
        context.Movies.Add(movie);
        await context.SaveChangesAsync();

        MovieRepository repository = new MovieRepository(context);

        movie.Title = "Updated Inception";
        movie.Duration = 150;

        await repository.UpdateMovie(movie);
        await context.SaveChangesAsync();

        Movie? result = await context.Movies.FindAsync(movie.Id);

        Assert.NotNull(result);
        Assert.Equal("Updated Inception", result.Title);
        Assert.Equal(150, result.Duration);
    }

    [Fact]
    public async Task DeleteMovie_DeletesExistingMovie()
    {
        using CinemaGoDbContext context = CreateContext();

        Movie movie = CreateMovie();
        context.Movies.Add(movie);
        await context.SaveChangesAsync();

        MovieRepository repository = new MovieRepository(context);

        await repository.DeleteMovie(movie.Id);
        await context.SaveChangesAsync();

        Movie? result = await context.Movies.FindAsync(movie.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteMovie_DoesNothingWhenMovieDoesNotExist()
    {
        using CinemaGoDbContext context = CreateContext();
        MovieRepository repository = new MovieRepository(context);

        await repository.DeleteMovie(999);
        await context.SaveChangesAsync();

        Assert.Empty(await context.Movies.ToListAsync());
    }
}
