using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Interfaces;
using CinemaGoEF.Core.Models.DTOs.MovieDTOs;
using CinemaGoEF.Core.Models.DTOs.SessionDTOs;
using CinemaGoEF.Core.Models.DTOs.BookingDTOs;
using CinemaGoEF.Core.Models.DTOs.TicketDTOs;
using CinemaGoEF.Core.Models.Entities;
using CinemaGoEF.UI.Helpers;
using Spectre.Console;

namespace CinemaGoEF.UI.Menus;

public class AdminMenu
{
    private readonly IMovieService _movieService;
    private readonly ISessionService _sessionService;
    private readonly IBookingService _bookingService;
    private readonly ITicketService _ticketService;
    private readonly IHallRepository _hallRepository;

    public AdminMenu(
        IMovieService movieService,
        ISessionService sessionService,
        IBookingService bookingService,
        ITicketService ticketService,
        IHallRepository hallRepository)
    {
        _movieService = movieService;
        _sessionService = sessionService;
        _bookingService = bookingService;
        _ticketService = ticketService;
        _hallRepository = hallRepository;
    }

    public async Task Show()
    {
        bool isRunning = true;

        while (isRunning)
        {
            ConsoleTheme.ShowTitle("Admin");

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[mediumpurple]Admin Menu[/]")
                    .HighlightStyle(ConsoleTheme.PrimaryStyle())
                    .AddChoices(
                        "View Movies",
                        "Add Movie",
                        "Delete Movie",
                        "View Sessions",
                        "Add Session",
                        "Cancel Session",
                        "View Bookings",
                        "View Tickets",
                        "Cancel Booking",
                        "Logout"));

            try
            {
                switch (choice)
                {
                    case "View Movies":
                        await ViewMovies();
                        break;

                    case "Add Movie":
                        await AddMovie();
                        break;

                    case "Delete Movie":
                        await DeleteMovie();
                        break;

                    case "View Sessions":
                        await ViewSessions();
                        break;

                    case "Add Session":
                        await AddSession();
                        break;

                    case "Cancel Session":
                        await CancelSession();
                        break;

                    case "View Bookings":
                        await ViewBookings();
                        break;

                    case "View Tickets":
                        await ViewTickets();
                        break;

                    case "Cancel Booking":
                        await CancelBooking();
                        break;

                    case "Logout":
                        isRunning = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                ConsoleTheme.ShowError(ex.Message);
                ConsoleTheme.Pause();
            }
        }
    }

    private async Task ViewMovies()
    {
        ConsoleTheme.ShowTitle("Movies");

        ICollection<MovieDto> movies = await _movieService.GetAllMovies();

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(ConsoleTheme.Primary);

        table.AddColumn("ID");
        table.AddColumn("Title");
        table.AddColumn("Director");
        table.AddColumn("Genre");
        table.AddColumn("Duration");
        table.AddColumn("Age Rating");

        foreach (MovieDto movie in movies)
        {
            table.AddRow(
                movie.Id.ToString(),
                Markup.Escape(movie.Title),
                Markup.Escape(movie.Director),
                Markup.Escape(movie.Genre),
                movie.Duration.ToString(),
                movie.AgeRating.ToString());
        }

        AnsiConsole.Write(table);
        ConsoleTheme.Pause();
    }

    private async Task AddMovie()
    {
        ConsoleTheme.ShowTitle("Add Movie");

        CreateMovieDto movie = new CreateMovieDto
        {
            Title = AnsiConsole.Ask<string>("Movie title:"),
            Director = AnsiConsole.Ask<string>("Director:"),
            Genre = AnsiConsole.Ask<string>("Genre:"),
            Duration = AnsiConsole.Ask<int>("Duration (minutes):"),
            AgeRating = AnsiConsole.Ask<int>("Age rating:")
        };

        await _movieService.AddMovie(movie);

        ConsoleTheme.ShowSuccess("Movie added successfully.");
        ConsoleTheme.Pause();
    }

    private async Task DeleteMovie()
    {
        ConsoleTheme.ShowTitle("Delete Movie");

        await ViewMovies();

        int movieId = AnsiConsole.Ask<int>("Enter movie ID:");

        await _movieService.DeleteMovie(movieId);

        ConsoleTheme.ShowSuccess("Movie deleted successfully.");
        ConsoleTheme.Pause();
    }

    private async Task ViewSessions()
    {
        ConsoleTheme.ShowTitle("Sessions");

        ICollection<SessionDto> sessions = await _sessionService.GetAllSessions();

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(ConsoleTheme.Primary);

        table.AddColumn("ID");
        table.AddColumn("Movie ID");
        table.AddColumn("Hall ID");
        table.AddColumn("Start Time");
        table.AddColumn("Standard Price");
        table.AddColumn("VIP Price");
        table.AddColumn("Status");

        foreach (SessionDto session in sessions)
        {
            table.AddRow(
                session.Id.ToString(),
                session.MovieId.ToString(),
                session.HallId.ToString(),
                session.StartTime.ToString("dd.MM.yyyy HH:mm"),
                session.StandardPrice.ToString("0.00"),
                session.VipPrice.ToString("0.00"),
                session.Status.ToString());
        }

        AnsiConsole.Write(table);
        ConsoleTheme.Pause();
    }

    private async Task AddSession()
    {
        ConsoleTheme.ShowTitle("Add Session");

        ICollection<MovieDto> movies = await _movieService.GetAllMovies();
        ICollection<Hall> halls = await _hallRepository.GetAll();

        if (!movies.Any() || !halls.Any())
        {
            ConsoleTheme.ShowError("You need at least one movie and one hall.");
            ConsoleTheme.Pause();
            return;
        }

        AnsiConsole.MarkupLine("[mediumpurple]Available Movies[/]");

        foreach (MovieDto movie in movies)
        {
            AnsiConsole.MarkupLine($"{movie.Id}. {Markup.Escape(movie.Title)}");
        }

        int movieId = AnsiConsole.Ask<int>("Movie ID:");

        AnsiConsole.MarkupLine("\n[mediumpurple]Available Halls[/]");

        foreach (Hall hall in halls)
        {
            AnsiConsole.MarkupLine($"{hall.Id}. {Markup.Escape(hall.Name)}");
        }

        int hallId = AnsiConsole.Ask<int>("Hall ID:");

        DateTime startTime = AnsiConsole.Ask<DateTime>(
            "Start date and time (yyyy-MM-dd HH:mm):");

        decimal standardPrice = AnsiConsole.Ask<decimal>("Standard ticket price:");

        decimal vipPrice = AnsiConsole.Ask<decimal>("VIP ticket price:");

        CreateSessionDto session = new CreateSessionDto
        {
            MovieId = movieId,
            HallId = hallId,
            StartTime = startTime,
            StandardPrice = standardPrice,
            VipPrice = vipPrice
        };

        await _sessionService.CreateSession(session);

        ConsoleTheme.ShowSuccess("Session added successfully.");
        ConsoleTheme.Pause();
    }

    private async Task CancelSession()
    {
        ConsoleTheme.ShowTitle("Cancel Session");

        await ViewSessions();

        int sessionId = AnsiConsole.Ask<int>("Enter session ID:");

        await _sessionService.CancelSession(sessionId);

        ConsoleTheme.ShowSuccess("Session cancelled successfully.");
        ConsoleTheme.Pause();
    }

    private async Task ViewBookings()
    {
        ConsoleTheme.ShowTitle("Bookings");

        ICollection<BookingDto> bookings = await _bookingService.GetAllBookings();

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(ConsoleTheme.Primary);

        table.AddColumn("ID");
        table.AddColumn("User ID");
        table.AddColumn("Session ID");
        table.AddColumn("Status");
        table.AddColumn("Seat IDs");

        foreach (BookingDto booking in bookings)
        {
            table.AddRow(
                booking.Id.ToString(),
                booking.UserId.ToString(),
                booking.SessionId.ToString(),
                booking.Status.ToString(),
                string.Join(", ", booking.SeatIds));
        }

        AnsiConsole.Write(table);
        ConsoleTheme.Pause();
    }

    private async Task ViewTickets()
    {
        ConsoleTheme.ShowTitle("Tickets");

        ICollection<TicketDto> tickets = await _ticketService.GetAllTickets();

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(ConsoleTheme.Primary);

        table.AddColumn("ID");
        table.AddColumn("Booking ID");
        table.AddColumn("Seat ID");
        table.AddColumn("Ticket Code");
        table.AddColumn("Price");
        table.AddColumn("Type");
        table.AddColumn("Refunded");

        foreach (TicketDto ticket in tickets)
        {
            table.AddRow(
                ticket.Id.ToString(),
                ticket.BookingId.ToString(),
                ticket.SeatId.ToString(),
                Markup.Escape(ticket.TicketCode),
                ticket.Price.ToString("0.00"),
                ticket.TicketType.ToString(),
                ticket.IsRefunded.ToString());
        }

        AnsiConsole.Write(table);
        ConsoleTheme.Pause();
    }

    private async Task CancelBooking()
    {
        ConsoleTheme.ShowTitle("Cancel Booking");

        await ViewBookings();

        int bookingId = AnsiConsole.Ask<int>("Enter booking ID:");

        await _bookingService.CancelBookingByAdmin(bookingId);

        ConsoleTheme.ShowSuccess("Booking cancelled successfully.");
        ConsoleTheme.Pause();
    }
}