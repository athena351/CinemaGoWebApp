using AutoMapper;
using CinemaGoEF.Application.Services.Implementations;
using CinemaGoEF.Core.Enums;
using CinemaGoEF.Core.Interfaces;
using CinemaGoEF.Core.Models.DTOs.BookingDTOs;
using CinemaGoEF.Core.Models.Entities;
using Moq;
using Xunit;
using Assert = Xunit.Assert;

namespace CinemaGoEF.Tests.ServiceTests;

public class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _bookingRepository = new();
    private readonly Mock<ISessionRepository> _sessionRepository = new();
    private readonly Mock<ISeatRepository> _seatRepository = new();
    private readonly Mock<ITicketRepository> _ticketRepository = new();
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IEmailService> _emailService = new();

    private BookingService CreateService()
    {
        return new BookingService(
            _bookingRepository.Object,
            _sessionRepository.Object,
            _seatRepository.Object,
            _ticketRepository.Object,
            _userRepository.Object,
            _unitOfWork.Object,
            _mapper.Object,
            _emailService.Object);
    }

    private void SetupBookingMapping()
    {
        _mapper
            .Setup(m => m.Map<BookingDto>(It.IsAny<Booking>()))
            .Returns((Booking booking) => new BookingDto
            {
                Id = booking.Id,
                UserId = booking.UserId,
                SessionId = booking.SessionId,
                Status = booking.Status,
                SeatIds = booking.Seats.Select(s => s.Id).ToList()
            });

        _mapper
            .Setup(m => m.Map<ICollection<BookingDto>>(It.IsAny<object>()))
            .Returns((object source) => ((ICollection<Booking>)source)
                .Select(booking => new BookingDto
                {
                    Id = booking.Id,
                    UserId = booking.UserId,
                    SessionId = booking.SessionId,
                    Status = booking.Status,
                    SeatIds = booking.Seats.Select(s => s.Id).ToList()
                })
                .ToList());
    }

    private User CreateUser()
    {
        return new User
        {
            Id = 1,
            Username = "TestUser",
            Email = "test@test.com",
            Password = "password",
            Balance = 100
        };
    }

    private Session CreateSession()
    {
        return new Session
        {
            Id = 1,
            HallId = 1,
            StartTime = DateTime.Now.AddDays(1),
            Status = SESSION_STATUS.Active
        };
    }

    private Seat CreateSeat(int id = 1, int hallId = 1)
    {
        return new Seat
        {
            Id = id,
            HallId = hallId,
            Row = 1,
            Number = id
        };
    }

    private Booking CreateBooking()
    {
        return new Booking
        {
            Id = 1,
            UserId = 1,
            SessionId = 1,
            Status = BOOKING_STATUS.Confirmed,
            Seats = new List<Seat> { CreateSeat() }
        };
    }


    [Fact]
    public async Task GetAllBookings_ReturnsAllBookings()
    {
        SetupBookingMapping();

        List<Booking> bookings = new()
        {
            CreateBooking(),
            new Booking
            {
                Id = 2,
                UserId = 2,
                SessionId = 1,
                Status = BOOKING_STATUS.Confirmed
            }
        };

        _bookingRepository.Setup(r => r.GetAllBooking()).ReturnsAsync(bookings);

        BookingService service = CreateService();

        ICollection<BookingDto> result = await service.GetAllBookings();

        Assert.Equal(2, result.Count);
    }
    

    [Fact]
    public async Task GetBookingById_ReturnsBooking_WhenBookingExists()
    {
        SetupBookingMapping();

        Booking booking = CreateBooking();

        _bookingRepository.Setup(r => r.GetBookingById(1)).ReturnsAsync(booking);

        BookingService service = CreateService();

        BookingDto? result = await service.GetBookingById(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal(1, result.UserId);
    }

    [Fact]
    public async Task GetBookingById_ReturnsNull_WhenBookingDoesNotExist()
    {
        _bookingRepository.Setup(r => r.GetBookingById(1)).ReturnsAsync((Booking?)null);

        BookingService service = CreateService();

        BookingDto? result = await service.GetBookingById(1);

        Assert.Null(result);
    }
    

    [Fact]
    public async Task GetUserBookings_ReturnsOnlyUserBookings()
    {
        SetupBookingMapping();

        List<Booking> bookings = new()
        {
            CreateBooking(),
            new Booking
            {
                Id = 2,
                UserId = 2,
                SessionId = 1,
                Status = BOOKING_STATUS.Confirmed
            }
        };

        _bookingRepository.Setup(r => r.GetAllBooking()).ReturnsAsync(bookings);

        BookingService service = CreateService();

        ICollection<BookingDto> result = await service.GetUserBookings(1);

        Assert.Single(result);
        Assert.All(result, booking => Assert.Equal(1, booking.UserId));
    }
    

    [Fact]
    public async Task GetSessionBookings_ReturnsOnlySessionBookings()
    {
        SetupBookingMapping();

        List<Booking> bookings = new()
        {
            CreateBooking(),
            new Booking
            {
                Id = 2,
                UserId = 2,
                SessionId = 2,
                Status = BOOKING_STATUS.Confirmed
            }
        };

        _bookingRepository.Setup(r => r.GetAllBooking()).ReturnsAsync(bookings);

        BookingService service = CreateService();

        ICollection<BookingDto> result = await service.GetSessionBookings(1);

        Assert.Single(result);
        Assert.All(result, booking => Assert.Equal(1, booking.SessionId));
    }
    

    [Fact]
    public async Task CreateBooking_ThrowsException_WhenNoSeatsSelected()
    {
        BookingService service = CreateService();

        CreateBookingDto dto = new()
        {
            UserId = 1,
            SessionId = 1,
            SeatIds = new List<int>()
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateBooking(dto));
    }

    [Fact]
    public async Task CreateBooking_ThrowsException_WhenDuplicateSeatsSelected()
    {
        BookingService service = CreateService();

        CreateBookingDto dto = new()
        {
            UserId = 1,
            SessionId = 1,
            SeatIds = new List<int> { 1, 1 }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateBooking(dto));
    }

    [Fact]
    public async Task CreateBooking_ThrowsException_WhenUserDoesNotExist()
    {
        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync((User?)null);

        BookingService service = CreateService();

        CreateBookingDto dto = new()
        {
            UserId = 1,
            SessionId = 1,
            SeatIds = new List<int> { 1 }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateBooking(dto));
    }

    [Fact]
    public async Task CreateBooking_ThrowsException_WhenSessionDoesNotExist()
    {
        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(CreateUser());

        _sessionRepository
            .Setup(r => r.GetSessionById(1))
            .ReturnsAsync((Session?)null);

        BookingService service = CreateService();

        CreateBookingDto dto = new()
        {
            UserId = 1,
            SessionId = 1,
            SeatIds = new List<int> { 1 }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateBooking(dto));
    }

    [Fact]
    public async Task CreateBooking_ThrowsException_WhenSessionAlreadyStarted()
    {
        Session session = CreateSession();
        session.StartTime = DateTime.Now.AddMinutes(-10);

        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(CreateUser());

        _sessionRepository.Setup(r => r.GetSessionById(1)).ReturnsAsync(session);

        BookingService service = CreateService();

        CreateBookingDto dto = new()
        {
            UserId = 1,
            SessionId = 1,
            SeatIds = new List<int> { 1 }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateBooking(dto));
    }

    [Fact]
    public async Task CreateBooking_ThrowsException_WhenSeatDoesNotExist()
    {
        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(CreateUser());

        _sessionRepository.Setup(r => r.GetSessionById(1)).ReturnsAsync(CreateSession());

        _seatRepository.Setup(r => r.GetById(1)).ReturnsAsync((Seat?)null);

        BookingService service = CreateService();

        CreateBookingDto dto = new()
        {
            UserId = 1,
            SessionId = 1,
            SeatIds = new List<int> { 1 }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateBooking(dto));
    }

    [Fact]
    public async Task CreateBooking_ThrowsException_WhenSeatBelongsToAnotherHall()
    {
        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(CreateUser());

        _sessionRepository.Setup(r => r.GetSessionById(1)).ReturnsAsync(CreateSession());

        _seatRepository.Setup(r => r.GetById(1)).ReturnsAsync(CreateSeat(1, 2));

        BookingService service = CreateService();

        CreateBookingDto dto = new()
        {
            UserId = 1,
            SessionId = 1,
            SeatIds = new List<int> { 1 }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateBooking(dto));
    }

    [Fact]
    public async Task CreateBooking_ThrowsException_WhenSeatIsAlreadyBooked()
    {
        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(CreateUser());

        _sessionRepository.Setup(r => r.GetSessionById(1)).ReturnsAsync(CreateSession());

        _seatRepository.Setup(r => r.GetById(1)).ReturnsAsync(CreateSeat());

        _bookingRepository.Setup(r => r.GetAllBooking()).ReturnsAsync(new List<Booking> { CreateBooking() });

        BookingService service = CreateService();

        CreateBookingDto dto = new()
        {
            UserId = 1,
            SessionId = 1,
            SeatIds = new List<int> { 1 }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateBooking(dto));
    }

    [Fact]
    public async Task CreateBooking_CreatesBooking_WhenDataIsValid()
    {
        SetupBookingMapping();

        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(CreateUser());

        _sessionRepository.Setup(r => r.GetSessionById(1)).ReturnsAsync(CreateSession());

        _seatRepository.Setup(r => r.GetById(1)).ReturnsAsync(CreateSeat());

        _bookingRepository.Setup(r => r.GetAllBooking()).ReturnsAsync(new List<Booking>());

        BookingService service = CreateService();

        CreateBookingDto dto = new()
        {
            UserId = 1,
            SessionId = 1,
            SeatIds = new List<int> { 1 }
        };

        BookingDto result = await service.CreateBooking(dto);

        Assert.Equal(1, result.UserId);
        Assert.Equal(1, result.SessionId);
        Assert.Equal(BOOKING_STATUS.Confirmed, result.Status);
        Assert.Contains(1, result.SeatIds);

        _bookingRepository.Verify(r => r.AddBooking(It.IsAny<Booking>()), Times.Once);

        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
    

    [Fact]
    public async Task CancelBooking_ThrowsException_WhenBookingDoesNotExist()
    {
        _bookingRepository.Setup(r => r.GetBookingById(1)).ReturnsAsync((Booking?)null);

        BookingService service = CreateService();

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CancelBooking(1, 1));
    }

    [Fact]
    public async Task CancelBooking_ThrowsException_WhenBookingBelongsToAnotherUser()
    {
        _bookingRepository.Setup(r => r.GetBookingById(1)).ReturnsAsync(CreateBooking());

        BookingService service = CreateService();

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CancelBooking(2, 1));
    }

    [Fact]
    public async Task CancelBooking_ThrowsException_WhenBookingIsAlreadyCancelled()
    {
        Booking booking = CreateBooking();
        booking.Status = BOOKING_STATUS.Cancelled;

        _bookingRepository.Setup(r => r.GetBookingById(1)).ReturnsAsync(booking);

        BookingService service = CreateService();

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CancelBooking(1, 1));
    }

    [Fact]
    public async Task CancelBooking_CancelsBookingAndRefundsTickets()
    {
        Booking booking = CreateBooking();
        User user = CreateUser();

        StandardTicket ticket = new()
        {
            Id = 1,
            BookingId = 1,
            SeatId = 1,
            TicketCode = "TICKET001",
            Price = 20,
            IsRefunded = false
        };

        _bookingRepository.Setup(r => r.GetBookingById(1)).ReturnsAsync(booking);

        _sessionRepository.Setup(r => r.GetSessionById(1)).ReturnsAsync(CreateSession());

        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(user);

        _ticketRepository.Setup(r => r.GetAll()).ReturnsAsync(new List<Ticket> { ticket });

        BookingService service = CreateService();

        await service.CancelBooking(1, 1);

        Assert.Equal(BOOKING_STATUS.Cancelled, booking.Status);
        Assert.Equal(120, user.Balance);
        Assert.True(ticket.IsRefunded);

        _bookingRepository.Verify(r => r.UpdateBooking(booking), Times.Once);

        _userRepository.Verify(r => r.UpdateUser(user), Times.Once);

        _ticketRepository.Verify(r => r.Update(ticket), Times.Once);

        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
    

    [Fact]
    public async Task CancelBookingByAdmin_CancelsBookingAndRefundsTickets()
    {
        Booking booking = CreateBooking();
        User user = CreateUser();

        StandardTicket ticket = new()
        {
            Id = 1,
            BookingId = 1,
            SeatId = 1,
            TicketCode = "TICKET001",
            Price = 30,
            IsRefunded = false
        };

        _bookingRepository.Setup(r => r.GetBookingById(1)).ReturnsAsync(booking);

        _sessionRepository.Setup(r => r.GetSessionById(1)).ReturnsAsync(CreateSession());

        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(user);

        _ticketRepository.Setup(r => r.GetAll()).ReturnsAsync(new List<Ticket> { ticket });

        BookingService service = CreateService();

        await service.CancelBookingByAdmin(1);

        Assert.Equal(BOOKING_STATUS.Cancelled, booking.Status);
        Assert.Equal(130, user.Balance);
        Assert.True(ticket.IsRefunded);

        _bookingRepository.Verify(r => r.UpdateBooking(booking), Times.Once);

        _userRepository.Verify(r => r.UpdateUser(user), Times.Once);

        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
    

    [Fact]
    public async Task CancelBookingsForSession_CancelsBookingsRefundsAndSendsEmail()
    {
        Booking booking = CreateBooking();
        User user = CreateUser();

        StandardTicket ticket = new()
        {
            Id = 1,
            BookingId = 1,
            SeatId = 1,
            TicketCode = "TICKET001",
            Price = 25,
            IsRefunded = false
        };

        _bookingRepository.Setup(r => r.GetAllBooking()).ReturnsAsync(new List<Booking> { booking });

        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(user);

        _ticketRepository.Setup(r => r.GetAll()).ReturnsAsync(new List<Ticket> { ticket });

        BookingService service = CreateService();

        await service.CancelBookingsForSession(1);

        Assert.Equal(BOOKING_STATUS.Cancelled, booking.Status);
        Assert.Equal(125, user.Balance);
        Assert.True(ticket.IsRefunded);

        _bookingRepository.Verify(r => r.UpdateBooking(booking), Times.Once);

        _userRepository.Verify(r => r.UpdateUser(user), Times.Once);

        _ticketRepository.Verify(r => r.Update(ticket), Times.Once);

        _emailService.Verify(e => e.SendEmail(
                user.Email,
                "Session Cancelled",
                It.Is<string>(body => body.Contains(user.Username))),
            Times.Once);

        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
