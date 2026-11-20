using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Enums;
using CinemaGoEF.Core.Interfaces;
using CinemaGoEF.Core.Models.DTOs.BookingDTOs;
using CinemaGoEF.Core.Models.DTOs.MovieDTOs;
using CinemaGoEF.Core.Models.DTOs.SessionDTOs;
using CinemaGoEF.Core.Models.DTOs.TicketDTOs;
using CinemaGoEF.Core.Models.DTOs.UserDTOs;
using CinemaGoEF.Core.Models.Entities;
using CinemaGoEF.UI.Helpers;
using Spectre.Console;

namespace CinemaGoEF.UI.Menus;

public class CustomerMenu
{
    private readonly IUserService _userService;
    private readonly IMovieService _movieService;
    private readonly ISessionService _sessionService;
    private readonly IBookingService _bookingService;
    private readonly ITicketService _ticketService;
    private readonly ISeatRepository _seatRepository;
    private readonly IHallRepository _hallRepository;
    private readonly ExceptionHandler _exceptionHandler;

    private UserDto _user = null!;

    public CustomerMenu(
        IUserService userService,
        IMovieService movieService,
        ISessionService sessionService,
        IBookingService bookingService,
        ITicketService ticketService,
        ISeatRepository seatRepository,
        IHallRepository hallRepository,
        ExceptionHandler exceptionHandler)
    {
        _userService = userService;
        _movieService = movieService;
        _sessionService = sessionService;
        _bookingService = bookingService;
        _ticketService = ticketService;
        _seatRepository = seatRepository;
        _hallRepository = hallRepository;
        _exceptionHandler = exceptionHandler;
    }

    public async Task Show(UserDto user)
    {
        _user = user;

        while (true)
        {
            try
            {
                ConsoleTheme.ShowTitle("CinemaGo");

                string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                        .Title($"[bold #D8B4FE]Welcome, {Markup.Escape(_user.Username)}![/]")
                        .PageSize(10)
                        .HighlightStyle(ConsoleTheme.PrimaryStyle())
                        .AddChoices(
                            "View Movies",
                            "Search Movies",
                            "View Sessions",
                            "Most Popular Movie",
                            "Book Seats",
                            "My Balance",
                            "My Bookings",
                            "Cancel Booking",
                            "Buy Ticket",
                            "Logout"));

                switch (choice)
                {
                    case "View Movies":
                        await ViewMovies();
                        break;

                    case "Search Movies":
                        await SearchMovies();
                        break;

                    case "View Sessions":
                        await ViewSessions();
                        break;

                    case "Most Popular Movie":
                        await MostPopularMovie();
                        break;

                    case "Book Seats":
                        await BookSeats();
                        break;

                    case "My Balance":
                        await ShowBalance();
                        break;

                    case "My Bookings":
                        await ViewMyBookings();
                        break;

                    case "Cancel Booking":
                        await CancelBooking();
                        break;

                    case "Buy Ticket":
                        await BuyTicket();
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
            AnsiConsole.MarkupLine("[yellow]There are no movies available.[/]");
            ConsoleTheme.Pause();
            return;
        }

        ShowMoviesTable(movies);

        ConsoleTheme.Pause();
    }

    private async Task SearchMovies()
    {
        ConsoleTheme.ShowTitle("Search Movies");

        string searchString = AnsiConsole.Ask<string>("[bold white]Movie title or director (leave empty to skip):[/]");

        string genre = AnsiConsole.Ask<string>("[bold white]Genre (leave empty to skip):[/]");

        string maxDurationText = AnsiConsole.Ask<string>("[bold white]Maximum duration in minutes (leave empty to skip):[/]");

        string ageRatingText = AnsiConsole.Ask<string>("[bold white]Age rating (leave empty to skip):[/]");

        int? maxDuration = null;
        int? ageRating = null;

        if (!string.IsNullOrWhiteSpace(maxDurationText))
        {
            maxDuration = int.Parse(maxDurationText);
        }

        if (!string.IsNullOrWhiteSpace(ageRatingText))
        {
            ageRating = int.Parse(ageRatingText);
        }

        ICollection<MovieDto> movies = await _movieService.SearchMovies(
            string.IsNullOrWhiteSpace(searchString) ? null : searchString,
            string.IsNullOrWhiteSpace(genre) ? null : genre, maxDuration, ageRating);

        if (movies.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No matching movies found.[/]");
            ConsoleTheme.Pause();
            return;
        }

        ShowMoviesTable(movies);

        ConsoleTheme.Pause();
    }

    private void ShowMoviesTable(ICollection<MovieDto> movies)
    {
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
                movie.Duration + " min",
                movie.AgeRating.ToString());
        }

        AnsiConsole.Write(table);
    }


private async Task ViewSessions()
{
    ConsoleTheme.ShowTitle("Sessions");

    ICollection<MovieDto> movies = await _movieService.GetAllMovies();

    if (movies.Count == 0)
    {
        AnsiConsole.MarkupLine("[yellow]There are no movies available.[/]");
        ConsoleTheme.Pause();
        return;
    }

    string filterChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("[bold white]Filter sessions:[/]")
            .HighlightStyle(ConsoleTheme.PrimaryStyle())
            .AddChoices("All Sessions", "By Movie", "By Date"));

    int? movieId = null;
    DateTime? date = null;

    if (filterChoice == "By Movie")
    {
        List<string> choices = new List<string>();

        foreach (MovieDto movie in movies)
        {
            choices.Add($"{movie.Title} | ID: {movie.Id}");
        }

        string selectedChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[bold white]Choose a movie:[/]")
                .HighlightStyle(ConsoleTheme.PrimaryStyle())
                .AddChoices(choices));

        int selectedIndex = choices.IndexOf(selectedChoice);
        movieId = movies.ElementAt(selectedIndex).Id;
    }
    else if (filterChoice == "By Date")
    {
        date = AnsiConsole.Ask<DateTime>("[bold white]Enter date (yyyy-MM-dd):[/]");
    }

    ICollection<SessionDto> sessions = await _sessionService.FilterSessions(movieId, date);

    ICollection<Hall> halls = await _hallRepository.GetAll();

    if (sessions.Count == 0)
    {
        AnsiConsole.MarkupLine("[yellow]No sessions found.[/]");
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
    table.AddColumn("[bold #D8B4FE]Available Seats[/]");

    foreach (SessionDto session in sessions)
    {
        MovieDto? movie = movies.FirstOrDefault(item => item.Id == session.MovieId);

        Hall? hall = halls.FirstOrDefault(item => item.Id == session.HallId);

        ICollection<Seat> allSeats = await _seatRepository.GetAll();

        int totalSeats = allSeats.Count(seat => seat.HallId == session.HallId);

        ICollection<BookingDto> bookings = await _bookingService.GetSessionBookings(session.Id);

        HashSet<int> occupiedSeatIds = bookings
            .Where(booking => booking.Status == BOOKING_STATUS.Confirmed)
            .SelectMany(booking => booking.SeatIds)
            .ToHashSet();

        int availableSeats = totalSeats - occupiedSeatIds.Count;

        table.AddRow(
            session.Id.ToString(),
            Markup.Escape(movie?.Title ?? "Unknown"),
            Markup.Escape(hall?.Name ?? "Unknown"),
            session.StartTime.ToString("dd.MM.yyyy"),
            session.StartTime.ToString("HH:mm"),
            session.StandardPrice.ToString("0.00"),
            session.VipPrice.ToString("0.00"),
            availableSeats.ToString());
    }

    AnsiConsole.Write(table);

    ConsoleTheme.Pause();
}


    private async Task MostPopularMovie()
    {
        ConsoleTheme.ShowTitle("Most Popular Movie");

        ICollection<SessionDto> sessions = await _sessionService.GetAllSessions();
        ICollection<MovieDto> movies = await _movieService.GetAllMovies();

        if (sessions.Count == 0 || movies.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No movie data found.[/]");
            ConsoleTheme.Pause();
            return;
        }

        Dictionary<int, int> movieBookings = new Dictionary<int, int>();

        foreach (SessionDto session in sessions)
        {
            ICollection<BookingDto> bookings = await _bookingService.GetSessionBookings(session.Id);

            int confirmedCount = bookings.Count(booking => booking.Status == BOOKING_STATUS.Confirmed);

            if (movieBookings.ContainsKey(session.MovieId))
            {
                movieBookings[session.MovieId] += confirmedCount;
            }
            else
            {
                movieBookings.Add(session.MovieId, confirmedCount);
            }
        }

        KeyValuePair<int, int> popularMovie = movieBookings.OrderByDescending(item => item.Value).First();

        MovieDto? movie = movies.FirstOrDefault(item => item.Id == popularMovie.Key);

        if (movie == null || popularMovie.Value == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no bookings yet.[/]");
            ConsoleTheme.Pause();
            return;
        }

        AnsiConsole.Write(new Panel(
                $"[bold white]Movie:[/] [bold #D8B4FE]{Markup.Escape(movie.Title)}[/]\n\n" +
                $"[bold white]Director:[/] {Markup.Escape(movie.Director)}\n\n" +
                $"[bold white]Genre:[/] {Markup.Escape(movie.Genre)}\n\n" +
                $"[bold white]Bookings:[/] [green]{popularMovie.Value}[/]")
                .Header("[bold #D8B4FE]Most Popular Movie[/]")
                .Border(BoxBorder.Rounded)
                .BorderStyle(new Style(ConsoleTheme.Primary))
                .Padding(2, 1));

        ConsoleTheme.Pause();
    }

    private async Task BookSeats()
    {
        ConsoleTheme.ShowTitle("Book Seats");

        ICollection<SessionDto> sessions = await _sessionService.GetAllSessions();

        List<SessionDto> activeSessions = sessions
            .Where(session => session.Status == SESSION_STATUS.Active && session.StartTime > DateTime.Now)
            .OrderBy(session => session.StartTime)
            .ToList();

        if (activeSessions.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No available sessions.[/]");
            ConsoleTheme.Pause();
            return;
        }

        ICollection<MovieDto> movies = await _movieService.GetAllMovies();
        ICollection<Hall> halls = await _hallRepository.GetAll();

        Table table = new Table().Border(TableBorder.Rounded).BorderStyle(new Style(ConsoleTheme.Primary));

        table.AddColumn("[bold #D8B4FE]ID[/]");
        table.AddColumn("[bold #D8B4FE]Movie[/]");
        table.AddColumn("[bold #D8B4FE]Hall[/]");
        table.AddColumn("[bold #D8B4FE]Start Time[/]");
        table.AddColumn("[bold #D8B4FE]Standard[/]");
        table.AddColumn("[bold #D8B4FE]VIP[/]");

        foreach (SessionDto session in activeSessions)
        {
            MovieDto? movie = movies.FirstOrDefault(m => m.Id == session.MovieId);
            Hall? hall = halls.FirstOrDefault(h => h.Id == session.HallId);

            table.AddRow(
                session.Id.ToString(),
                Markup.Escape(movie?.Title ?? "Unknown"),
                Markup.Escape(hall?.Name ?? "Unknown"),
                session.StartTime.ToString("dd.MM.yyyy HH:mm"),
                session.StandardPrice.ToString("0.00"),
                session.VipPrice.ToString("0.00"));
        }

        AnsiConsole.Write(table);

        int sessionId = AnsiConsole.Ask<int>("[bold white]Enter session ID:[/]");

        SessionDto? selectedSession = activeSessions.FirstOrDefault(session => session.Id == sessionId);

        if (selectedSession == null)
        {
            AnsiConsole.MarkupLine("[red]Invalid session ID.[/]");
            ConsoleTheme.Pause();
            return;
        }

        Hall? selectedHall = halls.FirstOrDefault(hall => hall.Id == selectedSession.HallId);

        if (selectedHall == null)
        {
            AnsiConsole.MarkupLine("[red]Hall not found.[/]");
            ConsoleTheme.Pause();
            return;
        }

        ICollection<Seat> allSeats = await _seatRepository.GetAll();

        List<Seat> seats = allSeats
            .Where(seat => seat.HallId == selectedSession.HallId)
            .OrderBy(seat => seat.Row)
            .ThenBy(seat => seat.Number)
            .ToList();

        if (seats.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No seats found for this hall.[/]");
            ConsoleTheme.Pause();
            return;
        }

        ICollection<BookingDto> bookings =
            await _bookingService.GetSessionBookings(sessionId);

        HashSet<int> occupiedSeatIds = bookings
            .Where(booking => booking.Status == BOOKING_STATUS.Confirmed)
            .SelectMany(booking => booking.SeatIds)
            .ToHashSet();

        List<Seat> availableSeats = seats
            .Where(seat => !occupiedSeatIds.Contains(seat.Id))
            .ToList();

        if (availableSeats.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]All seats are occupied.[/]");
            ConsoleTheme.Pause();
            return;
        }

        List<int> selectedSeatIds = SelectSeats(seats, availableSeats, occupiedSeatIds, selectedSession);

        if (selectedSeatIds.Count == 0)
        {
            return;
        }

        MovieDto? selectedMovie = await _movieService.GetMovieById(selectedSession.MovieId);

        AnsiConsole.Clear();

        AnsiConsole.Write(new Rule("[bold]Confirm Booking[/]").RuleStyle("purple"));

        AnsiConsole.WriteLine();

        AnsiConsole.Write(new Panel(
                $"[bold white]Movie:[/] {Markup.Escape(selectedMovie?.Title ?? "Unknown")}\n\n" +
                $"[bold white]Hall:[/] {Markup.Escape(selectedHall.Name)}\n\n" +
                $"[bold white]Date:[/] {selectedSession.StartTime:dd.MM.yyyy}\n\n" +
                $"[bold white]Time:[/] {selectedSession.StartTime:HH:mm}\n\n" +
                $"[bold white]Seats:[/] {selectedSeatIds.Count}")
                .Header("[bold #D8B4FE]Booking Summary[/]")
                .Border(BoxBorder.Rounded)
                .BorderStyle(new Style(ConsoleTheme.Primary))
                .Padding(2, 1));

        AnsiConsole.WriteLine();

        bool confirm = AnsiConsole.Confirm("[bold]Do you want to confirm this booking?[/]");

        if (!confirm)
        {
            return;
        }

        CreateBookingDto bookingDto = new CreateBookingDto
        {
            UserId = _user.Id,
            SessionId = sessionId,
            SeatIds = selectedSeatIds
        };

        await _bookingService.CreateBooking(bookingDto);

        AnsiConsole.Clear();

        AnsiConsole.Write(new Panel(
                "[bold white]Your booking has been confirmed successfully.[/]\n\n" +
                $"[bold #D8B4FE]Seats:[/] {selectedSeatIds.Count}\n" +
                $"[bold #D8B4FE]Hall:[/] {Markup.Escape(selectedHall.Name)}\n" +
                $"[bold #D8B4FE]Date:[/] {selectedSession.StartTime:dd.MM.yyyy}\n" +
                $"[bold #D8B4FE]Time:[/] {selectedSession.StartTime:HH:mm}")
                .Header("[bold green]BOOKING CONFIRMED[/]")
                .Border(BoxBorder.Double)
                .BorderStyle(new Style(ConsoleTheme.Success))
                .Padding(2, 1));

        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine("[grey]Your seats have been reserved.[/]");

        ConsoleTheme.Pause();
    }

    private List<int> SelectSeats(List<Seat> seats, List<Seat> availableSeats, HashSet<int> occupiedSeatIds, SessionDto selectedSession)
    {
        List<int> selectedSeatIds = new List<int>();

        Seat currentSeat = availableSeats[0];

        bool finished = false;

        while (!finished)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(new Rule("[bold #D8B4FE]Select Your Seats[/]").RuleStyle("purple"));

            AnsiConsole.WriteLine();

            AnsiConsole.MarkupLine("[bold white]                         SCREEN[/]");

            AnsiConsole.WriteLine();

            List<IGrouping<int, Seat>> seatRows = seats
                .GroupBy(seat => seat.Row)
                .OrderBy(group => group.Key)
                .ToList();

            foreach (IGrouping<int, Seat> row in seatRows)
            {
                Console.Write($"Row {row.Key,2}   ");

                foreach (Seat seat in row.OrderBy(seat => seat.Number))
                {
                    bool isOccupied = occupiedSeatIds.Contains(seat.Id);
                    bool isSelected = selectedSeatIds.Contains(seat.Id);
                    bool isCurrent = seat.Id == currentSeat.Id;

                    string seatText = seat.Number.ToString().PadLeft(2);

                    if (isOccupied)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write($"[ X{seatText} ]");
                    }
                    else if (isCurrent)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($" >{seatText} < ");
                    }
                    else if (isSelected)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write($"[ S{seatText} ]");
                    }
                    else if (seat.SeatType == SEAT_TYPE.Vip)
                    {
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.Write($"[ V{seatText} ]");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write($"[ O{seatText} ]");
                    }

                    Console.ResetColor();
                    Console.Write(' ');
                }

                Console.WriteLine();
            }

            AnsiConsole.WriteLine();

            AnsiConsole.MarkupLine(
                "[green]O = Available[/]    " +
                "[purple]V = VIP[/]    " +
                "[red]X = Occupied[/]");

            AnsiConsole.MarkupLine(
                "[yellow]S = Selected[/]    " +
                "[white]> = Current[/]");

            AnsiConsole.WriteLine();

            decimal totalPrice = 0;

            foreach (int seatId in selectedSeatIds)
            {
                Seat? selectedSeat = availableSeats.FirstOrDefault(seat => seat.Id == seatId);

                if (selectedSeat == null)
                {
                    continue;
                }

                if (selectedSeat.SeatType == SEAT_TYPE.Vip)
                {
                    totalPrice += selectedSession.VipPrice;
                }
                else
                {
                    totalPrice += selectedSession.StandardPrice;
                }
            }

            AnsiConsole.MarkupLine($"[bold #c49fad]Selected seats: {selectedSeatIds.Count}[/]");

            AnsiConsole.MarkupLine($"[bold #D8B4FE]Total price: {totalPrice:0.00} GEL[/]");

            AnsiConsole.WriteLine();

            AnsiConsole.MarkupLine(
                "[grey]Arrow keys = Move   " +
                "Space = Select   " +
                "Enter = Continue   " +
                "Esc = Back[/]");

            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.LeftArrow)
            {
                Seat? previousSeat = FindPreviousSeat(availableSeats, currentSeat);

                if (previousSeat != null)
                {
                    currentSeat = previousSeat;
                }
            }
            else if (key.Key == ConsoleKey.RightArrow)
            {
                Seat? nextSeat = FindNextSeat(availableSeats, currentSeat);

                if (nextSeat != null)
                {
                    currentSeat = nextSeat;
                }
            }
            else if (key.Key == ConsoleKey.UpArrow)
            {
                Seat? upperSeat = FindVerticalSeat(availableSeats, currentSeat, -1);

                if (upperSeat != null)
                {
                    currentSeat = upperSeat;
                }
            }
            else if (key.Key == ConsoleKey.DownArrow)
            {
                Seat? lowerSeat = FindVerticalSeat(availableSeats, currentSeat, 1);

                if (lowerSeat != null)
                {
                    currentSeat = lowerSeat;
                }
            }
            else if (key.Key == ConsoleKey.Spacebar || key.KeyChar == ' ')
            {
                if (selectedSeatIds.Contains(currentSeat.Id))
                {
                    selectedSeatIds.Remove(currentSeat.Id);
                }
                else
                {
                    selectedSeatIds.Add(currentSeat.Id);
                }
            }
            else if (key.Key == ConsoleKey.Enter)
            {
                if (selectedSeatIds.Count == 0)
                {
                    AnsiConsole.MarkupLine("[yellow]Please select at least one seat.[/]");

                    Console.ReadKey(true);
                }
                else
                {
                    finished = true;
                }
            }
            else if (key.Key == ConsoleKey.Escape)
            {
                return new List<int>();
            }
        }

        return selectedSeatIds;
    }

    private Seat? FindPreviousSeat(List<Seat> availableSeats, Seat currentSeat)
    {
        Seat? previousSeat = null;

        foreach (Seat seat in availableSeats)
        {
            if (seat.Row != currentSeat.Row ||
                seat.Number >= currentSeat.Number)
            {
                continue;
            }

            if (previousSeat == null || seat.Number > previousSeat.Number)
            {
                previousSeat = seat;
            }
        }

        return previousSeat;
    }

    private Seat? FindNextSeat(List<Seat> availableSeats, Seat currentSeat)
    {
        Seat? nextSeat = null;

        foreach (Seat seat in availableSeats)
        {
            if (seat.Row != currentSeat.Row || seat.Number <= currentSeat.Number)
            {
                continue;
            }

            if (nextSeat == null || seat.Number < nextSeat.Number)
            {
                nextSeat = seat;
            }
        }

        return nextSeat;
    }

    private Seat? FindVerticalSeat(List<Seat> availableSeats, Seat currentSeat, int direction)
    {
        Seat? candidate = null;

        int bestRowDistance = int.MaxValue;
        int bestNumberDistance = int.MaxValue;

        foreach (Seat seat in availableSeats)
        {
            if (direction < 0 && seat.Row >= currentSeat.Row)
            {
                continue;
            }

            if (direction > 0 && seat.Row <= currentSeat.Row)
            {
                continue;
            }

            int rowDistance = Math.Abs(seat.Row - currentSeat.Row);
            int numberDistance = Math.Abs(seat.Number - currentSeat.Number);

            if (rowDistance < bestRowDistance || (rowDistance == bestRowDistance && numberDistance < bestNumberDistance))
            {
                candidate = seat;
                bestRowDistance = rowDistance;
                bestNumberDistance = numberDistance;
            }
        }

        return candidate;
    }

    private async Task ViewMyBookings()
    {
        ConsoleTheme.ShowTitle("My Bookings");

        ICollection<BookingDto> bookings = await _bookingService.GetUserBookings(_user.Id);

        if (bookings.Count == 0)
        {
            AnsiConsole.Write(new Panel("[yellow]You don't have any bookings yet.[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderStyle(new Style(ConsoleTheme.Warning)));

            ConsoleTheme.Pause();
            return;
        }

        ICollection<TicketDto> tickets = await _ticketService.GetAllTickets();
        ICollection<MovieDto> movies = await _movieService.GetAllMovies();
        ICollection<Hall> halls = await _hallRepository.GetAll();

        Table table = new Table().Border(TableBorder.Rounded).BorderStyle(new Style(ConsoleTheme.Primary));

        table.ShowRowSeparators = true;

        table.AddColumn("[bold #D8B4FE]Movie[/]");
        table.AddColumn("[bold #D8B4FE]Hall[/]");
        table.AddColumn("[bold #D8B4FE]Date[/]");
        table.AddColumn("[bold #D8B4FE]Time[/]");
        table.AddColumn("[bold #D8B4FE]Seats[/]");
        table.AddColumn("[bold #D8B4FE]Status[/]");

        int displayedBookings = 0;

        foreach (BookingDto booking in bookings)
        {
            SessionDto? session = await _sessionService.GetSessionById(booking.SessionId);

            if (session == null)
            {
                continue;
            }

            MovieDto? movie = movies.FirstOrDefault(item => item.Id == session.MovieId);

            Hall? hall = halls.FirstOrDefault(item => item.Id == session.HallId);

            bool hasTicket = tickets.Any(ticket => ticket.BookingId == booking.Id && !ticket.IsRefunded);

            string status;

            if (booking.Status == BOOKING_STATUS.Cancelled)
            {
                status = "[red]Cancelled[/]";
            }
            else if (hasTicket)
            {
                status = "[green]Purchased[/]";
            }
            else
            {
                status = "[yellow]Reserved[/]";
            }

            table.AddRow(
                Markup.Escape(movie?.Title ?? "Unknown"),
                Markup.Escape(hall?.Name ?? "Unknown"),
                session.StartTime.ToString("dd.MM.yyyy"),
                session.StartTime.ToString("HH:mm"),
                booking.SeatIds.Count.ToString(),
                status);

            displayedBookings++;
        }

        AnsiConsole.Write(table);

        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine($"[bold #c1abd1]Total bookings: {displayedBookings}[/]");

        ConsoleTheme.Pause();
    }

    private async Task CancelBooking()
    {
        ConsoleTheme.ShowTitle("Cancel Booking");

        ICollection<BookingDto> bookings = await _bookingService.GetUserBookings(_user.Id);

        List<BookingDto> activeBookings = bookings
            .Where(booking => booking.Status == BOOKING_STATUS.Confirmed)
            .ToList();

        if (activeBookings.Count == 0)
        {
            AnsiConsole.Write(new Panel("[yellow]You don't have any active bookings.[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderStyle(new Style(ConsoleTheme.Warning)));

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
                $"{movie?.Title ?? "Unknown Movie"} | " +
                $"{hall?.Name ?? "Unknown Hall"} | " +
                $"{session.StartTime:dd.MM.yyyy HH:mm} | " +
                $"Seats: {booking.SeatIds.Count}");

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

        await _bookingService.CancelBooking(_user.Id, selectedBooking.Id);

        AnsiConsole.Clear();

        AnsiConsole.Write(new Panel(
                "[bold white]Your booking has been cancelled successfully.[/]\n\n" +
                "[grey]If applicable, the ticket amount has been refunded to your balance.[/]")
                .Header("[bold yellow]BOOKING CANCELLED[/]")
                .Border(BoxBorder.Rounded)
                .BorderStyle(new Style(ConsoleTheme.Warning))
                .Padding(2, 1));

        ConsoleTheme.Pause();
    }

    private async Task BuyTicket()
    {
        ConsoleTheme.ShowTitle("Buy Ticket");

        ICollection<BookingDto> bookings = await _bookingService.GetUserBookings(_user.Id);

        List<BookingDto> activeBookings = bookings
            .Where(booking => booking.Status == BOOKING_STATUS.Confirmed)
            .ToList();

        ICollection<TicketDto> tickets = await _ticketService.GetAllTickets();

        List<BookingDto> availableBookings = activeBookings
            .Where(booking => !tickets.Any(ticket => ticket.BookingId == booking.Id))
            .ToList();

        if (availableBookings.Count == 0)
        {
            AnsiConsole.WriteLine();

            AnsiConsole.MarkupLine("[yellow]You don't have any bookings available for purchase.[/]");

            AnsiConsole.MarkupLine("[grey]All your bookings may already have tickets.[/]");

            ConsoleTheme.Pause();
            return;
        }

        List<BookingDto> selectableBookings = new List<BookingDto>();
        List<string> choices = new List<string>();

        foreach (BookingDto booking in availableBookings)
        {
            SessionDto? session = await _sessionService.GetSessionById(booking.SessionId);

            if (session == null)
            {
                continue;
            }

            MovieDto? movie = await _movieService.GetMovieById(session.MovieId);

            if (movie == null)
            {
                continue;
            }

            choices.Add(
                $"{movie.Title} | " +
                $"{session.StartTime:dd.MM.yyyy HH:mm} | " +
                $"Seats: {booking.SeatIds.Count}");

            selectableBookings.Add(booking);
        }

        if (choices.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No valid bookings available for purchase.[/]");

            ConsoleTheme.Pause();
            return;
        }

        string selectedChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[bold white]Select a booking:[/]")
                .PageSize(8)
                .HighlightStyle(ConsoleTheme.PrimaryStyle())
                .AddChoices(choices));

        int selectedIndex = choices.IndexOf(selectedChoice);
        BookingDto selectedBooking = selectableBookings[selectedIndex];

        string usePromo = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[bold white]Do you have a promo code?[/]")
                .HighlightStyle(ConsoleTheme.PrimaryStyle())
                .AddChoices("Yes", "No"));

        string? promoCode = null;

        if (usePromo == "Yes")
        {
            promoCode = AnsiConsole.Ask<string>("[bold white]Enter promo code:[/]");
        }

        ICollection<TicketDto> purchasedTickets = await _ticketService.PurchaseTickets(_user.Id, selectedBooking.Id, promoCode);

        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine("[green]Ticket purchased successfully![/]");

        Table table = new Table().Border(TableBorder.Rounded).BorderStyle(new Style(ConsoleTheme.Primary));

        table.AddColumn("[bold #D8B4FE]Ticket Code[/]");
        table.AddColumn("[bold #D8B4FE]Seat ID[/]");
        table.AddColumn("[bold #D8B4FE]Type[/]");
        table.AddColumn("[bold #D8B4FE]Price[/]");

        foreach (TicketDto ticket in purchasedTickets)
        {
            table.AddRow(
                Markup.Escape(ticket.TicketCode),
                ticket.SeatId.ToString(),
                ticket.TicketType.ToString(),
                ticket.Price.ToString("0.00") + " GEL");
        }

        AnsiConsole.Write(table);

        ConsoleTheme.Pause();
    }

    private async Task ShowBalance()
    {
        ConsoleTheme.ShowTitle("My Balance");

        decimal balance = await _userService.GetBalance(_user.Id);

        AnsiConsole.Write(new Panel(
                "[bold white]Current Balance[/]\n\n" +
                $"[bold #D8B4FE]{balance:0.00} GEL[/]")
                .Header("[bold #D8B4FE]Wallet[/]")
                .Border(BoxBorder.Double)
                .BorderStyle(new Style(ConsoleTheme.Primary))
                .Padding(2, 1));

        AnsiConsole.WriteLine();

        string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[bold white]Choose an option:[/]")
                .HighlightStyle(ConsoleTheme.PrimaryStyle())
                .AddChoices("Add Balance", "Back"));

        if (choice == "Add Balance")
        {
            await AddBalance();
        }
    }

    private async Task AddBalance()
    {
        ConsoleTheme.ShowTitle("Add Balance");

        decimal amount = AnsiConsole.Ask<decimal>("[bold white]Enter amount to add:[/]");

        if (amount <= 0)
        {
            AnsiConsole.MarkupLine("[red]Amount must be greater than zero.[/]");

            ConsoleTheme.Pause();
            return;
        }

        await _userService.AddBalance(_user.Id, amount);

        decimal balance = await _userService.GetBalance(_user.Id);

        AnsiConsole.Clear();

        AnsiConsole.Write(new Panel(
                $"[bold white]Successfully added:[/] " +
                $"[bold #D8B4FE]{amount:0.00} GEL[/]\n\n" +
                $"[bold white]Current Balance:[/] " +
                $"[bold #D8B4FE]{balance:0.00} GEL[/]")
                .Header("[bold green]BALANCE UPDATED[/]")
                .Border(BoxBorder.Rounded)
                .BorderStyle(new Style(ConsoleTheme.Success))
                .Padding(2, 1));

        ConsoleTheme.Pause();
    }
}
