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

    private UserDto _user = null!;

    public CustomerMenu(
        IUserService userService,
        IMovieService movieService,
        ISessionService sessionService,
        IBookingService bookingService,
        ITicketService ticketService,
        ISeatRepository seatRepository)
    {
        _userService = userService;
        _movieService = movieService;
        _sessionService = sessionService;
        _bookingService = bookingService;
        _ticketService = ticketService;
        _seatRepository = seatRepository;
    }

    public async Task Show(UserDto user)
    {
        _user = user;

        bool isRunning = true;

        while (isRunning)
        {
            ConsoleTheme.ShowTitle("CinemaGo");

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"[mediumpurple]Welcome, {Markup.Escape(_user.Username)}![/]")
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

            try
            {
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
                        await MyBookings();
                        break;

                    case "Cancel Booking":
                        await CancelBooking();
                        break;

                    case "Buy Ticket":
                        await BuyTicket();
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

        if (!movies.Any())
        {
            AnsiConsole.MarkupLine("[yellow]No movies found.[/]");
            ConsoleTheme.Pause();
            return;
        }

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(ConsoleTheme.Primary);

        table.AddColumn("ID");
        table.AddColumn("Title");
        table.AddColumn("Director");
        table.AddColumn("Genre");
        table.AddColumn("Duration");
        table.AddColumn("Age");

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

    private async Task SearchMovies()
    {
        ConsoleTheme.ShowTitle("Search Movies");

        string search = AnsiConsole.Ask<string>("Movie title, director or genre:");

        ICollection<MovieDto> movies =
            await _movieService.SearchMovies(search, null, null, null);

        if (!movies.Any())
        {
            AnsiConsole.MarkupLine("[yellow]No matching movies found.[/]");
            ConsoleTheme.Pause();
            return;
        }

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(ConsoleTheme.Primary);

        table.AddColumn("ID");
        table.AddColumn("Title");
        table.AddColumn("Director");
        table.AddColumn("Genre");
        table.AddColumn("Duration");
        table.AddColumn("Age");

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

    private async Task ViewSessions()
    {
        ConsoleTheme.ShowTitle("Sessions");

        ICollection<SessionDto> sessions = await _sessionService.GetAllSessions();

        ICollection<MovieDto> movies = await _movieService.GetAllMovies();

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(ConsoleTheme.Primary);

        table.AddColumn("ID");
        table.AddColumn("Movie");
        table.AddColumn("Hall");
        table.AddColumn("Date");
        table.AddColumn("Standard");
        table.AddColumn("VIP");
        table.AddColumn("Status");

        foreach (SessionDto session in sessions)
        {
            MovieDto? movie = movies.FirstOrDefault(m => m.Id == session.MovieId);

            table.AddRow(
                session.Id.ToString(),
                movie == null ? "Unknown" : Markup.Escape(movie.Title),
                session.HallId.ToString(),
                session.StartTime.ToString("dd.MM.yyyy HH:mm"),
                session.StandardPrice.ToString("0.00"),
                session.VipPrice.ToString("0.00"),
                session.Status.ToString());
        }

        AnsiConsole.Write(table);
        ConsoleTheme.Pause();
    }

    private async Task MostPopularMovie()
    {
        ConsoleTheme.ShowTitle("Most Popular Movie");

        ICollection<SessionDto> sessions = await _sessionService.GetAllSessions();

        ICollection<MovieDto> movies = await _movieService.GetAllMovies();

        if (!sessions.Any() || !movies.Any())
        {
            AnsiConsole.MarkupLine("[yellow]No movie data found.[/]");
            ConsoleTheme.Pause();
            return;
        }

        Dictionary<int, int> movieBookings = new Dictionary<int, int>();

        foreach (SessionDto session in sessions)
        {
            ICollection<BookingDto> bookings = await _bookingService.GetSessionBookings(session.Id);

            int count = bookings.Count(
                b => b.Status == BOOKING_STATUS.Confirmed);

            if (movieBookings.ContainsKey(session.MovieId))
            {
                movieBookings[session.MovieId] += count;
            }
            else
            {
                movieBookings[session.MovieId] = count;
            }
        }

        KeyValuePair<int, int> popular = movieBookings
            .OrderByDescending(x => x.Value)
            .First();

        MovieDto? movieResult = movies.FirstOrDefault(m => m.Id == popular.Key);

        if (movieResult == null)
        {
            AnsiConsole.MarkupLine("[yellow]No popular movie found.[/]");
        }
        else
        {
            Panel panel = new Panel(
                $"[white]Movie:[/] [mediumpurple]{Markup.Escape(movieResult.Title)}[/]\n" +
                $"[white]Bookings:[/] [green]{popular.Value}[/]")
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(ConsoleTheme.Primary),
                Header = new PanelHeader(" Most Popular Movie ")
            };

            AnsiConsole.Write(panel);
        }

        ConsoleTheme.Pause();
    }

    private async Task BookSeats()
    {
        ConsoleTheme.ShowTitle("Book Seats");

        ICollection<SessionDto> sessions = await _sessionService.GetAllSessions();

        List<SessionDto> activeSessions = sessions
            .Where(s => s.Status == SESSION_STATUS.Active && s.StartTime > DateTime.Now)
            .OrderBy(s => s.StartTime)
            .ToList();

        if (!activeSessions.Any())
        {
            AnsiConsole.MarkupLine("[yellow]No available sessions.[/]");
            ConsoleTheme.Pause();
            return;
        }

        ICollection<MovieDto> movies = await _movieService.GetAllMovies();

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(ConsoleTheme.Primary);

        table.AddColumn("ID");
        table.AddColumn("Movie");
        table.AddColumn("Hall");
        table.AddColumn("Start Time");
        table.AddColumn("Standard");
        table.AddColumn("VIP");

        foreach (SessionDto session in activeSessions)
        {
            MovieDto? movie = movies.FirstOrDefault(m => m.Id == session.MovieId);

            table.AddRow(
                session.Id.ToString(),
                movie == null ? "Unknown" : Markup.Escape(movie.Title),
                session.HallId.ToString(),
                session.StartTime.ToString("dd.MM.yyyy HH:mm"),
                session.StandardPrice.ToString("0.00"),
                session.VipPrice.ToString("0.00"));
        }

        AnsiConsole.Write(table);

        int sessionId = AnsiConsole.Ask<int>("Enter session ID:");

        SessionDto? selectedSession = activeSessions.FirstOrDefault(s => s.Id == sessionId);

        if (selectedSession == null)
        {
            ConsoleTheme.ShowError("Invalid session ID.");
            ConsoleTheme.Pause();
            return;
        }

        ICollection<Seat> allSeats = await _seatRepository.GetAll();

        List<Seat> seats = allSeats
            .Where(s => s.HallId == selectedSession.HallId)
            .OrderBy(s => s.Row)
            .ThenBy(s => s.Number)
            .ToList();

        if (!seats.Any())
        {
            ConsoleTheme.ShowError("No seats found for this hall.");
            ConsoleTheme.Pause();
            return;
        }

        ICollection<BookingDto> bookings = await _bookingService.GetSessionBookings(sessionId);

        HashSet<int> occupiedSeatIds = bookings
            .Where(b => b.Status == BOOKING_STATUS.Confirmed)
            .SelectMany(b => b.SeatIds)
            .ToHashSet();

        List<int> selectedSeatIds = SelectSeats(seats, occupiedSeatIds);

        if (!selectedSeatIds.Any())
        {
            ConsoleTheme.ShowError("No seats selected.");
            ConsoleTheme.Pause();
            return;
        }

        CreateBookingDto booking = new CreateBookingDto
        {
            UserId = _user.Id,
            SessionId = selectedSession.Id,
            SeatIds = selectedSeatIds
        };

        await _bookingService.CreateBooking(booking);

        ConsoleTheme.ShowSuccess("Your seats have been booked successfully.");
        ConsoleTheme.Pause();
    }

    private List<int> SelectSeats(
        List<Seat> seats,
        HashSet<int> occupiedSeatIds)
    {
        List<int> selectedSeatIds = new List<int>();

        List<int> rows = seats
            .Select(s => s.Row)
            .Distinct()
            .OrderBy(r => r)
            .ToList();

        int currentRow = 0;
        int currentColumn = 0;

        List<Seat> currentRowSeats = seats
            .Where(s => s.Row == rows[currentRow])
            .OrderBy(s => s.Number)
            .ToList();

        while (true)
        {
            Console.Clear();

            AnsiConsole.Write(new FigletText("Select Seats")
                    .Centered()
                    .Color(ConsoleTheme.Primary));

            AnsiConsole.Write(new Rule().RuleStyle(ConsoleTheme.Primary).Centered());

            AnsiConsole.MarkupLine("[grey]Arrow keys: Move | Space: Select | Enter: Confirm | Esc: Back[/]\n");

            AnsiConsole.MarkupLine(
                "[cyan]O[/] Available   [red]X[/] Occupied   " +
                "[yellow]S[/] Selected   [magenta]V[/] VIP\n");

            AnsiConsole.Write(
                new Panel("[bold white]SCREEN[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderStyle(new Style(ConsoleTheme.Primary))
                    .Expand());

            AnsiConsole.WriteLine();

            foreach (int row in rows)
            {
                List<Seat> rowSeats = seats
                    .Where(s => s.Row == row)
                    .OrderBy(s => s.Number)
                    .ToList();

                AnsiConsole.Markup($"[grey]Row {row}: [/]" );

                for (int i = 0; i < rowSeats.Count; i++)
                {
                    Seat seat = rowSeats[i];

                    bool isCurrent = row == rows[currentRow] && i == currentColumn;

                    bool isOccupied = occupiedSeatIds.Contains(seat.Id);
                    bool isSelected = selectedSeatIds.Contains(seat.Id);
                    bool isVip = seat.SeatType.ToString() == "Vip";

                    string symbol;

                    if (isOccupied)
                    {
                        symbol = "[red]X[/]";
                    }
                    else if (isSelected)
                    {
                        symbol = "[yellow]S[/]";
                    }
                    else if (isVip)
                    {
                        symbol = "[magenta]V[/]";
                    }
                    else
                    {
                        symbol = "[green]O[/]";
                    }

                    if (isCurrent)
                    {
                        AnsiConsole.Markup($"[cyan bold]> {symbol} <[/] ");
                    }
                    else
                    {
                        AnsiConsole.Markup($"{symbol} ");
                    }
                }

                AnsiConsole.WriteLine();
            }

            AnsiConsole.MarkupLine($"\n[mediumpurple]Selected seats: {selectedSeatIds.Count}[/]");

            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Escape)
            {
                return new List<int>();
            }

            if (key.Key == ConsoleKey.UpArrow && currentRow > 0)
            {
                currentRow--;

                currentRowSeats = seats
                    .Where(s => s.Row == rows[currentRow])
                    .OrderBy(s => s.Number)
                    .ToList();

                currentColumn = Math.Min(currentColumn, currentRowSeats.Count - 1);
            }

            if (key.Key == ConsoleKey.DownArrow && currentRow < rows.Count - 1)
            {
                currentRow++;

                currentRowSeats = seats
                    .Where(s => s.Row == rows[currentRow])
                    .OrderBy(s => s.Number)
                    .ToList();

                currentColumn = Math.Min(currentColumn, currentRowSeats.Count - 1);
            }

            if (key.Key == ConsoleKey.LeftArrow && currentColumn > 0)
            {
                currentColumn--;
            }

            if (key.Key == ConsoleKey.RightArrow &&
                currentColumn < currentRowSeats.Count - 1)
            {
                currentColumn++;
            }

            Seat currentSeat = currentRowSeats[currentColumn];

            if (key.Key == ConsoleKey.Spacebar && !occupiedSeatIds.Contains(currentSeat.Id))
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

            if (key.Key == ConsoleKey.Enter)
            {
                return selectedSeatIds;
            }
        }
    }

    private async Task ShowBalance()
    {
        ConsoleTheme.ShowTitle("My Balance");

        decimal balance = await _userService.GetBalance(_user.Id);

        Panel panel = new Panel(
            $"[white]Your current balance:[/]\n\n" +
            $"[green bold]{balance:0.00} GEL[/]")
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(ConsoleTheme.Primary),
            Header = new PanelHeader(" Balance ")
        };

        AnsiConsole.Write(panel);

        string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("Would you like to add balance?")
                .HighlightStyle(ConsoleTheme.PrimaryStyle())
                .AddChoices("Yes", "No"));

        if (choice == "Yes")
        {
            decimal amount = AnsiConsole.Ask<decimal>("Enter amount to add:");

            await _userService.AddBalance(_user.Id, amount);

            ConsoleTheme.ShowSuccess("Balance added successfully.");
        }

        ConsoleTheme.Pause();
    }

    private async Task MyBookings()
    {
        ConsoleTheme.ShowTitle("My Bookings");

        ICollection<BookingDto> bookings = await _bookingService.GetUserBookings(_user.Id);

        if (!bookings.Any())
        {
            AnsiConsole.MarkupLine("[yellow]You have no bookings.[/]");
            ConsoleTheme.Pause();
            return;
        }

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(ConsoleTheme.Primary);

        table.AddColumn("ID");
        table.AddColumn("Session ID");
        table.AddColumn("Status");
        table.AddColumn("Seat IDs");

        foreach (BookingDto booking in bookings)
        {
            table.AddRow(
                booking.Id.ToString(),
                booking.SessionId.ToString(),
                booking.Status.ToString(),
                string.Join(", ", booking.SeatIds));
        }

        AnsiConsole.Write(table);
        ConsoleTheme.Pause();
    }

    private async Task CancelBooking()
    {
        ConsoleTheme.ShowTitle("Cancel Booking");

        ICollection<BookingDto> bookings = await _bookingService.GetUserBookings(_user.Id);

        List<BookingDto> activeBookings = bookings
            .Where(b => b.Status == BOOKING_STATUS.Confirmed)
            .ToList();

        if (!activeBookings.Any())
        {
            AnsiConsole.MarkupLine("[yellow]You have no active bookings.[/]");
            ConsoleTheme.Pause();
            return;
        }

        foreach (BookingDto booking in activeBookings)
        {
            AnsiConsole.MarkupLine(
                $"[mediumpurple]ID: {booking.Id}[/] | " +
                $"Session: {booking.SessionId} | " +
                $"Seats: {string.Join(", ", booking.SeatIds)}");
        }

        int bookingId = AnsiConsole.Ask<int>("Enter booking ID:");

        await _bookingService.CancelBooking(_user.Id, bookingId);

        ConsoleTheme.ShowSuccess("Booking cancelled successfully.");
        ConsoleTheme.Pause();
    }

    private async Task BuyTicket()
    {
        ConsoleTheme.ShowTitle("Buy Ticket");

        ICollection<BookingDto> bookings = await _bookingService.GetUserBookings(_user.Id);

        List<BookingDto> availableBookings = bookings
            .Where(b => b.Status == BOOKING_STATUS.Confirmed)
            .ToList();

        if (!availableBookings.Any())
        {
            AnsiConsole.MarkupLine("[yellow]You have no active bookings.[/]");
            ConsoleTheme.Pause();
            return;
        }

        foreach (BookingDto booking in availableBookings)
        {
            AnsiConsole.MarkupLine(
                $"[mediumpurple]ID: {booking.Id}[/] | " +
                $"Session: {booking.SessionId} | " +
                $"Seats: {string.Join(", ", booking.SeatIds)}");
        }

        int bookingId = AnsiConsole.Ask<int>("Enter booking ID:");

        string usePromo = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("Do you have a promo code?")
                .HighlightStyle(ConsoleTheme.PrimaryStyle())
                .AddChoices("Yes", "No"));

        string? promoCode = null;

        if (usePromo == "Yes")
        {
            promoCode = AnsiConsole.Ask<string>("Enter promo code:");
        }

        ICollection<TicketDto> tickets = await _ticketService.PurchaseTickets(_user.Id, bookingId, promoCode);

        ConsoleTheme.ShowSuccess("Tickets purchased successfully!");

        Table table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(ConsoleTheme.Primary);

        table.AddColumn("Ticket Code");
        table.AddColumn("Seat ID");
        table.AddColumn("Type");
        table.AddColumn("Price");

        foreach (TicketDto ticket in tickets)
        {
            table.AddRow(
                Markup.Escape(ticket.TicketCode),
                ticket.SeatId.ToString(),
                ticket.TicketType.ToString(),
                ticket.Price.ToString("0.00"));
        }

        AnsiConsole.Write(table);

        ConsoleTheme.Pause();
    }
}