using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Enums;
using CinemaGoEF.Core.Interfaces;
using CinemaGoEF.Core.Models.DTOs.BookingDTOs;
using CinemaGoEF.Core.Models.DTOs.MovieDTOs;
using CinemaGoEF.Core.Models.DTOs.SessionDTOs;
using CinemaGoEF.Core.Models.DTOs.TicketDTOs;
using CinemaGoEF.Core.Models.Entities;
using CinemaGoEF.UI.Helpers;
using Spectre.Console;

namespace CinemaGoEF.UI.Menus;

public class AdminMenu
{
    private readonly IMovieService _movieService;
    private readonly ISessionService _sessionService;
    private readonly IHallRepository _hallRepository;
    private readonly IBookingService _bookingService;
    private readonly ITicketService _ticketService;
    private readonly ExceptionHandler _exceptionHandler;
    private readonly IUserRepository _userRepository;

    public AdminMenu(
        IMovieService movieService,
        ISessionService sessionService,
        IHallRepository hallRepository,
        IBookingService bookingService,
        ITicketService ticketService,
        ExceptionHandler exceptionHandler,
        IUserRepository userRepository,
        ISeatRepository seatRepository)
    {
        _movieService = movieService;
        _sessionService = sessionService;
        _hallRepository = hallRepository;
        _bookingService = bookingService;
        _ticketService = ticketService;
        _exceptionHandler = exceptionHandler;
        _userRepository = userRepository;
    }

    public async Task Show()
    {
        while (true)
        {
            try
            {
                ConsoleTheme.ShowTitle("CinemaGo");

                string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                        .Title("[bold #D8B4FE]Admin Menu[/]")
                        .PageSize(10)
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
                        return;
                }
            }
            catch (Exception exception)
            {
                await _exceptionHandler.Handle(exception);
            }
        }
    }

    private async Task ViewMovies()
    {
        ConsoleTheme.ShowTitle("Movies");

        ICollection<MovieDto> movies = await _movieService.GetAllMovies();

        if (movies.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no movies.[/]");
            ConsoleTheme.Pause();
            return;
        }

        Table table = new Table().Border(TableBorder.Rounded).BorderStyle(new Style(ConsoleTheme.Primary));

        table.ShowRowSeparators = true;

        table.AddColumn("[bold #D8B4FE]ID[/]");
        table.AddColumn("[bold #D8B4FE]Title[/]");
        table.AddColumn("[bold #D8B4FE]Director[/]");
        table.AddColumn("[bold #D8B4FE]Genre[/]");
        table.AddColumn("[bold #D8B4FE]Duration[/]");
        table.AddColumn("[bold #D8B4FE]Age Rating[/]");

        foreach (MovieDto movie in movies)
        {
            table.AddRow(
                movie.Id.ToString(),
                Markup.Escape(movie.Title),
                Markup.Escape(movie.Director),
                Markup.Escape(movie.Genre),
                movie.Duration.ToString() + " min",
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
            Title = AnsiConsole.Ask<string>("[bold white]Movie title:[/]"),
            Director = AnsiConsole.Ask<string>("[bold white]Director:[/]"),
            Genre = AnsiConsole.Ask<string>("[bold white]Genre:[/]"),
            Duration = AnsiConsole.Ask<int>("[bold white]Duration (minutes):[/]"),
            AgeRating = AnsiConsole.Ask<int>("[bold white]Age rating:[/]")
        };

        await _movieService.AddMovie(movie);

        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine("[green]Movie added successfully.[/]");

        ConsoleTheme.Pause();
    }

    private async Task DeleteMovie()
    {
        ConsoleTheme.ShowTitle("Delete Movie");

        ICollection<MovieDto> movies = await _movieService.GetAllMovies();

        if (movies.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no movies to delete.[/]");
            ConsoleTheme.Pause();
            return;
        }

        foreach (MovieDto movie in movies)
        {
            AnsiConsole.MarkupLine($"[bold #D8B4FE]{movie.Id}.[/] {Markup.Escape(movie.Title)}");
        }

        int movieId = AnsiConsole.Ask<int>("[bold white]Enter movie ID:[/]");

        MovieDto? selectedMovie = movies.FirstOrDefault(movie => movie.Id == movieId);

        if (selectedMovie == null)
        {
            AnsiConsole.MarkupLine("[red]Movie not found.[/]");
            ConsoleTheme.Pause();
            return;
        }

        bool confirm = AnsiConsole.Confirm($"Are you sure you want to delete [bold]{Markup.Escape(selectedMovie.Title)}[/]?");

        if (!confirm)
        {
            return;
        }

        bool deleted = await _movieService.DeleteMovie(movieId);

        if (deleted)
        {
            AnsiConsole.MarkupLine("[green]Movie deleted successfully.[/]");
        }
        else
        {
            AnsiConsole.MarkupLine("[red]Movie could not be deleted.[/]");
        }

        ConsoleTheme.Pause();
    }

    private async Task ViewSessions()
    {
        ConsoleTheme.ShowTitle("Sessions");

        ICollection<SessionDto> sessions = await _sessionService.GetAllSessions();
        ICollection<MovieDto> movies = await _movieService.GetAllMovies();
        ICollection<Hall> halls = await _hallRepository.GetAll();

        if (sessions.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no sessions.[/]");
            ConsoleTheme.Pause();
            return;
        }

        Table table = new Table().Border(TableBorder.Rounded).BorderStyle(new Style(ConsoleTheme.Primary));

        table.ShowRowSeparators = true;

        table.AddColumn("[bold #D8B4FE]ID[/]");
        table.AddColumn("[bold #D8B4FE]Movie[/]");
        table.AddColumn("[bold #D8B4FE]Hall[/]");
        table.AddColumn("[bold #D8B4FE]Date[/]");
        table.AddColumn("[bold #D8B4FE]Time[/]");
        table.AddColumn("[bold #D8B4FE]Standard[/]");
        table.AddColumn("[bold #D8B4FE]VIP[/]");
        table.AddColumn("[bold #D8B4FE]Status[/]");

        foreach (SessionDto session in sessions)
        {
            MovieDto? movie = movies.FirstOrDefault(m => m.Id == session.MovieId);
            Hall? hall = halls.FirstOrDefault(h => h.Id == session.HallId);

            string status = session.Status == SESSION_STATUS.Active ? "[green]Active[/]" : "[red]Cancelled[/]";

            table.AddRow(
                session.Id.ToString(),
                Markup.Escape(movie?.Title ?? "Unknown"),
                Markup.Escape(hall?.Name ?? "Unknown"),
                session.StartTime.ToString("dd.MM.yyyy"),
                session.StartTime.ToString("HH:mm"),
                session.StandardPrice.ToString("0.00"),
                session.VipPrice.ToString("0.00"),
                status);
        }

        AnsiConsole.Write(table);
        ConsoleTheme.Pause();
    }

    private async Task AddSession()
    {
        ConsoleTheme.ShowTitle("Add Session");

        ICollection<MovieDto> movies = await _movieService.GetAllMovies();
        ICollection<Hall> halls = await _hallRepository.GetAll();

        if (movies.Count == 0 || halls.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]You need at least one movie and one hall.[/]");

            ConsoleTheme.Pause();
            return;
        }

        List<string> movieChoices = new List<string>();

        foreach (MovieDto movie in movies)
        {
            movieChoices.Add($"{movie.Title} | ID: {movie.Id}");
        }

        string selectedMovieChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[bold white]Choose a movie:[/]")
                .HighlightStyle(ConsoleTheme.PrimaryStyle())
                .AddChoices(movieChoices));

        int movieIndex = movieChoices.IndexOf(selectedMovieChoice);
        MovieDto selectedMovie = movies.ElementAt(movieIndex);

        List<string> hallChoices = new List<string>();

        foreach (Hall hall in halls)
        {
            hallChoices.Add($"{hall.Name} | ID: {hall.Id}");
        }

        string selectedHallChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[bold white]Choose a hall:[/]")
                .HighlightStyle(ConsoleTheme.PrimaryStyle())
                .AddChoices(hallChoices));

        int hallIndex = hallChoices.IndexOf(selectedHallChoice);
        Hall selectedHall = halls.ElementAt(hallIndex);

        DateTime startTime = AnsiConsole.Ask<DateTime>("[bold white]Start date and time (yyyy-MM-dd HH:mm):[/]");

        decimal standardPrice = AnsiConsole.Ask<decimal>("[bold white]Standard ticket price:[/]");

        decimal vipPrice = AnsiConsole.Ask<decimal>("[bold white]VIP ticket price:[/]");

        bool confirm = AnsiConsole.Confirm("[bold]Do you want to create this session?[/]");

        if (!confirm)
        {
            return;
        }

        CreateSessionDto session = new CreateSessionDto
        {
            MovieId = selectedMovie.Id,
            HallId = selectedHall.Id,
            StartTime = startTime,
            StandardPrice = standardPrice,
            VipPrice = vipPrice
        };

        await _sessionService.CreateSession(session);

        AnsiConsole.MarkupLine("[green]Session added successfully.[/]");

        ConsoleTheme.Pause();
    }

    private async Task CancelSession()
    {
        ConsoleTheme.ShowTitle("Cancel Session");

        ICollection<SessionDto> sessions = await _sessionService.GetAllSessions();

        List<SessionDto> activeSessions = sessions
            .Where(session => session.Status == SESSION_STATUS.Active && session.StartTime > DateTime.Now)
            .OrderBy(session => session.StartTime)
            .ToList();

        if (activeSessions.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no active sessions.[/]");
            ConsoleTheme.Pause();
            return;
        }

        ICollection<MovieDto> movies = await _movieService.GetAllMovies();
        ICollection<Hall> halls = await _hallRepository.GetAll();

        List<string> choices = new List<string>();

        foreach (SessionDto session in activeSessions)
        {
            MovieDto? movie = movies.FirstOrDefault(m => m.Id == session.MovieId);
            Hall? hall = halls.FirstOrDefault(h => h.Id == session.HallId);

            choices.Add(
                $"{movie?.Title ?? "Unknown"} | " +
                $"{hall?.Name ?? "Unknown"} | " +
                $"{session.StartTime:dd.MM.yyyy HH:mm} | ID: {session.Id}");
        }

        string selectedChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[bold white]Choose a session to cancel:[/]")
                .PageSize(8)
                .HighlightStyle(ConsoleTheme.PrimaryStyle())
                .AddChoices(choices));

        int selectedIndex = choices.IndexOf(selectedChoice);
        SessionDto selectedSession = activeSessions[selectedIndex];

        bool confirm = AnsiConsole.Confirm("[bold red]Are you sure you want to cancel this session?[/]");

        if (!confirm)
        {
            return;
        }

        await _sessionService.CancelSession(selectedSession.Id);

        AnsiConsole.MarkupLine("[green]Session cancelled successfully.[/]");

        ConsoleTheme.Pause();
    }

    private async Task ViewBookings()
    {
        ConsoleTheme.ShowTitle("Bookings");

        ICollection<BookingDto> bookings = await _bookingService.GetAllBookings();

        if (bookings.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no bookings.[/]");
            ConsoleTheme.Pause();
            return;
        }

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderStyle(new Style(ConsoleTheme.Primary));

        table.ShowRowSeparators = true;

        table.AddColumn("[bold #D8B4FE]ID[/]");
        table.AddColumn("[bold #D8B4FE]Customer[/]");
        table.AddColumn("[bold #D8B4FE]Movie[/]");
        table.AddColumn("[bold #D8B4FE]Hall[/]");
        table.AddColumn("[bold #D8B4FE]Date[/]");
        table.AddColumn("[bold #D8B4FE]Seats[/]");
        table.AddColumn("[bold #D8B4FE]Status[/]");

        foreach (BookingDto booking in bookings)
        {
            User? user = await _userRepository.GetUserById(booking.UserId);
            SessionDto? session = await _sessionService.GetSessionById(booking.SessionId);

            if (session == null)
            {
                continue;
            }

            MovieDto? movie = await _movieService.GetMovieById(session.MovieId);
            Hall? hall = await _hallRepository.GetById(session.HallId);

            string status = booking.Status == BOOKING_STATUS.Confirmed ? "[green]Confirmed[/]" : "[red]Cancelled[/]";

            table.AddRow(
                booking.Id.ToString(),
                Markup.Escape(user?.Username ?? "Unknown"),
                Markup.Escape(movie?.Title ?? "Unknown"),
                Markup.Escape(hall?.Name ?? "Unknown"),
                session.StartTime.ToString("dd.MM.yyyy HH:mm"),
                booking.SeatIds.Count.ToString(),
                status);
        }

        AnsiConsole.Write(table);
        ConsoleTheme.Pause();
    }

    private async Task ViewTickets()
    {
        ConsoleTheme.ShowTitle("Tickets");

        ICollection<TicketDto> tickets = await _ticketService.GetAllTickets();

        if (tickets.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no tickets.[/]");
            ConsoleTheme.Pause();
            return;
        }

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderStyle(new Style(ConsoleTheme.Primary));

        table.ShowRowSeparators = true;

        table.AddColumn("[bold #D8B4FE]ID[/]");
        table.AddColumn("[bold #D8B4FE]Booking[/]");
        table.AddColumn("[bold #D8B4FE]Seat[/]");
        table.AddColumn("[bold #D8B4FE]Ticket Code[/]");
        table.AddColumn("[bold #D8B4FE]Price[/]");
        table.AddColumn("[bold #D8B4FE]Type[/]");
        table.AddColumn("[bold #D8B4FE]Status[/]");

        foreach (TicketDto ticket in tickets)
        {
            string status = ticket.IsRefunded ? "[red]Refunded[/]" : "[green]Active[/]";

            table.AddRow(
                ticket.Id.ToString(),
                ticket.BookingId.ToString(),
                ticket.SeatId.ToString(),
                Markup.Escape(ticket.TicketCode),
                ticket.Price.ToString("0.00") + " GEL",
                ticket.TicketType.ToString(),
                status);
        }

        AnsiConsole.Write(table);
        ConsoleTheme.Pause();
    }

    private async Task CancelBooking()
    {
        ConsoleTheme.ShowTitle("Cancel Booking");

        ICollection<BookingDto> bookings = await _bookingService.GetAllBookings();

        List<BookingDto> activeBookings = bookings.Where(booking => booking.Status == BOOKING_STATUS.Confirmed).ToList();

        if (activeBookings.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no active bookings.[/]");
            ConsoleTheme.Pause();
            return;
        }

        List<BookingDto> selectableBookings = new List<BookingDto>();
        List<string> choices = new List<string>();

        foreach (BookingDto booking in activeBookings)
        {
            SessionDto? session = await _sessionService.GetSessionById(booking.SessionId);

            if (session == null)
            {
                continue;
            }

            MovieDto? movie = await _movieService.GetMovieById(session.MovieId);
            Hall? hall = await _hallRepository.GetById(session.HallId);

            choices.Add(
                $"{movie?.Title ?? "Unknown"} | " +
                $"{hall?.Name ?? "Unknown"} | " +
                $"{session.StartTime:dd.MM.yyyy HH:mm} | " +
                $"Booking ID: {booking.Id}");

            selectableBookings.Add(booking);
        }

        if (choices.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No valid bookings found.[/]");
            ConsoleTheme.Pause();
            return;
        }

        string selectedChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[bold white]Choose the booking you want to cancel:[/]")
                .PageSize(8)
                .HighlightStyle(ConsoleTheme.PrimaryStyle())
                .AddChoices(choices));

        int selectedIndex = choices.IndexOf(selectedChoice);
        BookingDto selectedBooking = selectableBookings[selectedIndex];

        bool confirm = AnsiConsole.Confirm("[bold red]Are you sure you want to cancel this booking?[/]");

        if (!confirm)
        {
            return;
        }

        await _bookingService.CancelBookingByAdmin(selectedBooking.Id);

        AnsiConsole.WriteLine();

        AnsiConsole.Write(new Panel(
                "[bold white]The booking has been cancelled successfully.[/]\n\n" +
                "[grey]If tickets were purchased, the amount has been refunded.[/]")
                .Header("[bold yellow]BOOKING CANCELLED[/]")
                .Border(BoxBorder.Rounded)
                .BorderStyle(new Style(ConsoleTheme.Warning))
                .Padding(2, 1));

        ConsoleTheme.Pause();
    }
}
