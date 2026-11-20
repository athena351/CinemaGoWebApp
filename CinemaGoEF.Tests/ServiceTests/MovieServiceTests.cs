using AutoMapper;
using CinemaGoEF.Application.Services.Implementations;
using CinemaGoEF.Core.Interfaces;
using CinemaGoEF.Core.Models.DTOs.MovieDTOs;
using CinemaGoEF.Core.Models.Entities;
using Moq;
using Xunit;
using Assert = Xunit.Assert;

namespace CinemaGoEF.Tests.ServiceTests;

public class MovieServiceTests
{
    private readonly Mock<IMovieRepository> _movieRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();

    private MovieService CreateService()
    {
        return new MovieService(_movieRepository.Object, _unitOfWork.Object, _mapper.Object);
    }

    private Movie CreateMovie(int id = 1)
    {
        return new Movie
        {
            Id = id,
            Title = "The Hobbit",
            Director = "Peter Jackson",
            Genre = "Fantasy",
            Duration = 169,
            AgeRating = 12
        };
    }

    private MovieDto CreateMovieDto(Movie movie)
    {
        return new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Director = movie.Director,
            Genre = movie.Genre,
            Duration = movie.Duration,
            AgeRating = movie.AgeRating
        };
    }

    private void SetupMovieMapping()
    {
        _mapper.Setup(m => m.Map<MovieDto>(It.IsAny<Movie>())).Returns((Movie movie) => CreateMovieDto(movie));

        _mapper
            .Setup(m => m.Map<ICollection<MovieDto>>(It.IsAny<object>()))
            .Returns((object source) => ((IEnumerable<Movie>)source)
                .Select(movie => CreateMovieDto(movie))
                .ToList());
    }
    

    [Fact]
    public async Task GetAllMovies_ReturnsAllMovies()
    {
        SetupMovieMapping();

        List<Movie> movies = new()
        {
            CreateMovie(1),
            CreateMovie(2)
        };

        _movieRepository.Setup(r => r.GetAllMovie()).ReturnsAsync(movies);

        MovieService service = CreateService();

        ICollection<MovieDto> result = await service.GetAllMovies();

        Assert.Equal(2, result.Count);
    }


    [Fact]
    public async Task GetMovieById_ReturnsMovie_WhenMovieExists()
    {
        SetupMovieMapping();

        Movie movie = CreateMovie();

        _movieRepository.Setup(r => r.GetMovieById(1)).ReturnsAsync(movie);

        MovieService service = CreateService();

        MovieDto? result = await service.GetMovieById(1);

        Assert.NotNull(result);
        Assert.Equal("The Hobbit", result.Title);
        Assert.Equal("Peter Jackson", result.Director);
    }

    [Fact]
    public async Task GetMovieById_ReturnsNull_WhenMovieDoesNotExist()
    {
        _movieRepository.Setup(r => r.GetMovieById(1)).ReturnsAsync((Movie?)null);

        MovieService service = CreateService();

        MovieDto? result = await service.GetMovieById(1);

        Assert.Null(result);
    }


    [Fact]
    public async Task AddMovie_AddsMovieSuccessfully()
    {
        SetupMovieMapping();

        _mapper.Setup(m => m.Map<Movie>(It.IsAny<CreateMovieDto>()))
            .Returns((CreateMovieDto dto) => new Movie
            {
                Title = dto.Title,
                Director = dto.Director,
                Genre = dto.Genre,
                Duration = dto.Duration,
                AgeRating = dto.AgeRating
            });

        CreateMovieDto dto = new()
        {
            Title = "Inception",
            Director = "Christopher Nolan",
            Genre = "Sci-Fi",
            Duration = 148,
            AgeRating = 13
        };

        MovieService service = CreateService();

        MovieDto result = await service.AddMovie(dto);

        Assert.Equal("Inception", result.Title);
        Assert.Equal("Christopher Nolan", result.Director);
        Assert.Equal("Sci-Fi", result.Genre);

        _movieRepository.Verify(r => r.AddMovie(It.IsAny<Movie>()), Times.Once);

        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }


    [Fact]
    public async Task UpdateMovie_UpdatesMovie_WhenMovieExists()
    {
        SetupMovieMapping();

        Movie movie = CreateMovie();

        UpdateMovieDto dto = new()
        {
            Title = "The Hobbit: An Unexpected Journey",
            Director = "Peter Jackson",
            Genre = "Adventure",
            Duration = 169,
            AgeRating = 12
        };

        _movieRepository.Setup(r => r.GetMovieById(1)).ReturnsAsync(movie);

        _mapper.Setup(m => m.Map(dto, movie))
            .Callback(() =>
            {
                movie.Title = dto.Title;
                movie.Director = dto.Director;
                movie.Genre = dto.Genre;
                movie.Duration = dto.Duration;
                movie.AgeRating = dto.AgeRating;
            });

        MovieService service = CreateService();

        MovieDto? result = await service.UpdateMovie(1, dto);

        Assert.NotNull(result);
        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(dto.Genre, result.Genre);

        _movieRepository.Verify(r => r.UpdateMovie(movie), Times.Once);

        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateMovie_ReturnsNull_WhenMovieDoesNotExist()
    {
        UpdateMovieDto dto = new()
        {
            Title = "Updated Movie",
            Director = "Director",
            Genre = "Drama",
            Duration = 120,
            AgeRating = 12
        };

        _movieRepository.Setup(r => r.GetMovieById(1)).ReturnsAsync((Movie?)null);

        MovieService service = CreateService();

        MovieDto? result = await service.UpdateMovie(1, dto);

        Assert.Null(result);

        _movieRepository.Verify(r => r.UpdateMovie(It.IsAny<Movie>()), Times.Never);

        _unitOfWork.Verify(
            u => u.SaveChangesAsync(),
            Times.Never);
    }


    [Fact]
    public async Task DeleteMovie_ReturnsTrue_WhenMovieExists()
    {
        Movie movie = CreateMovie();

        _movieRepository.Setup(r => r.GetMovieById(1)).ReturnsAsync(movie);

        MovieService service = CreateService();

        bool result = await service.DeleteMovie(1);

        Assert.True(result);

        _movieRepository.Verify(r => r.DeleteMovie(1), Times.Once);

        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteMovie_ReturnsFalse_WhenMovieDoesNotExist()
    {
        _movieRepository.Setup(r => r.GetMovieById(1)).ReturnsAsync((Movie?)null);

        MovieService service = CreateService();

        bool result = await service.DeleteMovie(1);

        Assert.False(result);

        _movieRepository.Verify(r => r.DeleteMovie(It.IsAny<int>()), Times.Never);

        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }


    [Fact]
    public async Task SearchMovies_FiltersByTitle()
    {
        SetupMovieMapping();

        List<Movie> movies = new()
        {
            CreateMovie(1),
            new Movie
            {
                Id = 2,
                Title = "The Matrix",
                Director = "Lana Wachowski",
                Genre = "Sci-Fi",
                Duration = 136,
                AgeRating = 16
            }
        };

        _movieRepository.Setup(r => r.GetAllMovie()).ReturnsAsync(movies);

        MovieService service = CreateService();

        ICollection<MovieDto> result = await service.SearchMovies("hobbit", null, null, null);

        Assert.Single(result);
        Assert.Equal("The Hobbit", result.First().Title);
    }

    [Fact]
    public async Task SearchMovies_FiltersByDirector()
    {
        SetupMovieMapping();

        List<Movie> movies = new()
        {
            CreateMovie(1),
            new Movie
            {
                Id = 2,
                Title = "The Matrix",
                Director = "Lana Wachowski",
                Genre = "Sci-Fi",
                Duration = 136,
                AgeRating = 16
            }
        };

        _movieRepository.Setup(r => r.GetAllMovie()).ReturnsAsync(movies);

        MovieService service = CreateService();

        ICollection<MovieDto> result = await service.SearchMovies("peter jackson", null, null, null);

        Assert.Single(result);
        Assert.Equal("The Hobbit", result.First().Title);
    }

    [Fact]
    public async Task SearchMovies_FiltersByGenre()
    {
        SetupMovieMapping();

        List<Movie> movies = new()
        {
            CreateMovie(1),
            new Movie
            {
                Id = 2,
                Title = "The Matrix",
                Director = "Lana Wachowski",
                Genre = "Sci-Fi",
                Duration = 136,
                AgeRating = 16
            }
        };

        _movieRepository.Setup(r => r.GetAllMovie()).ReturnsAsync(movies);

        MovieService service = CreateService();

        ICollection<MovieDto> result = await service.SearchMovies(null, "fantasy", null, null);

        Assert.Single(result);
        Assert.Equal("Fantasy", result.First().Genre);
    }

    [Fact]
    public async Task SearchMovies_FiltersByMaxDuration()
    {
        SetupMovieMapping();

        List<Movie> movies = new()
        {
            CreateMovie(1),
            new Movie
            {
                Id = 2,
                Title = "Short Movie",
                Director = "Director",
                Genre = "Drama",
                Duration = 90,
                AgeRating = 12
            }
        };

        _movieRepository.Setup(r => r.GetAllMovie()).ReturnsAsync(movies);

        MovieService service = CreateService();

        ICollection<MovieDto> result = await service.SearchMovies(null, null, 100, null);

        Assert.Single(result);
        Assert.Equal("Short Movie", result.First().Title);
    }

    [Fact]
    public async Task SearchMovies_FiltersByAgeRating()
    {
        SetupMovieMapping();

        List<Movie> movies = new()
        {
            CreateMovie(1),
            new Movie
            {
                Id = 2,
                Title = "The Matrix",
                Director = "Lana Wachowski",
                Genre = "Sci-Fi",
                Duration = 136,
                AgeRating = 16
            }
        };

        _movieRepository.Setup(r => r.GetAllMovie()).ReturnsAsync(movies);

        MovieService service = CreateService();

        ICollection<MovieDto> result = await service.SearchMovies(null, null, null, 16);

        Assert.Single(result);
        Assert.Equal("The Matrix", result.First().Title);
    }

    [Fact]
    public async Task SearchMovies_ReturnsEmptyCollection_WhenNoMovieMatches()
    {
        SetupMovieMapping();

        _movieRepository.Setup(r => r.GetAllMovie()).ReturnsAsync(new List<Movie> { CreateMovie() });

        MovieService service = CreateService();

        ICollection<MovieDto> result = await service.SearchMovies("Avatar", null, null, null);

        Assert.Empty(result);
    }

    [Fact]
    public async Task SearchMovies_FiltersByMultipleConditions()
    {
        SetupMovieMapping();

        List<Movie> movies = new()
        {
            CreateMovie(1),
            new Movie
            {
                Id = 2,
                Title = "Short Fantasy",
                Director = "Another Director",
                Genre = "Fantasy",
                Duration = 90,
                AgeRating = 12
            },
            new Movie
            {
                Id = 3,
                Title = "The Matrix",
                Director = "Lana Wachowski",
                Genre = "Sci-Fi",
                Duration = 136,
                AgeRating = 16
            }
        };

        _movieRepository.Setup(r => r.GetAllMovie()).ReturnsAsync(movies);

        MovieService service = CreateService();

        ICollection<MovieDto> result = await service.SearchMovies(null, "fantasy", 100, 12);

        Assert.Single(result);
        Assert.Equal("Short Fantasy", result.First().Title);
    }
}
