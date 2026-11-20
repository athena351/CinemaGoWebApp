using CinemaGoEF.Core.Models.Entities;
using CinemaGoEF.Infrastructure.Data;
using CinemaGoEF.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Assert = Xunit.Assert;

namespace CinemaGoEF.Tests.RepositoryTests;

public class BookingRepositoryTests
{
    private CinemaGoDbContext CreateContext()
    {
        DbContextOptions<CinemaGoDbContext> options = new DbContextOptionsBuilder<CinemaGoDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new CinemaGoDbContext(options);
    }

    private Booking CreateBooking()
    {
        return new Booking
        {
            UserId = 1,
            SessionId = 1
        };
    }

    [Fact]
    public async Task GetAllBooking_ReturnsAllBookings()
    {
        using CinemaGoDbContext context = CreateContext();
        BookingRepository repository = new BookingRepository(context);

        context.Bookings.Add(CreateBooking());
        context.Bookings.Add(new Booking
        {
            UserId = 2,
            SessionId = 2
        });

        await context.SaveChangesAsync();

        ICollection<Booking> bookings = await repository.GetAllBooking();

        Assert.Equal(2, bookings.Count);
    }

    [Fact]
    public async Task GetBookingById_ReturnsCorrectBooking()
    {
        using CinemaGoDbContext context = CreateContext();

        Booking booking = CreateBooking();
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();

        BookingRepository repository = new BookingRepository(context);

        Booking? result = await repository.GetBookingById(booking.Id);

        Assert.NotNull(result);
        Assert.Equal(booking.Id, result.Id);
        Assert.Equal(booking.UserId, result.UserId);
        Assert.Equal(booking.SessionId, result.SessionId);
    }

    [Fact]
    public async Task GetBookingById_ReturnsNullWhenBookingDoesNotExist()
    {
        using CinemaGoDbContext context = CreateContext();
        BookingRepository repository = new BookingRepository(context);

        Booking? result = await repository.GetBookingById(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddBooking_AddsBookingToDatabase()
    {
        using CinemaGoDbContext context = CreateContext();
        BookingRepository repository = new BookingRepository(context);

        Booking booking = CreateBooking();

        await repository.AddBooking(booking);
        await context.SaveChangesAsync();

        Booking? result = await context.Bookings.FindAsync(booking.Id);

        Assert.NotNull(result);
        Assert.Equal(booking.UserId, result.UserId);
        Assert.Equal(booking.SessionId, result.SessionId);
    }

    [Fact]
    public async Task UpdateBooking_UpdatesBookingData()
    {
        using CinemaGoDbContext context = CreateContext();

        Booking booking = CreateBooking();
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();

        BookingRepository repository = new BookingRepository(context);

        booking.UserId = 5;
        booking.SessionId = 10;

        await repository.UpdateBooking(booking);
        await context.SaveChangesAsync();

        Booking? result = await context.Bookings.FindAsync(booking.Id);

        Assert.NotNull(result);
        Assert.Equal(5, result.UserId);
        Assert.Equal(10, result.SessionId);
    }

    [Fact]
    public async Task DeleteBooking_DeletesExistingBooking()
    {
        using CinemaGoDbContext context = CreateContext();

        Booking booking = CreateBooking();
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();

        BookingRepository repository = new BookingRepository(context);

        await repository.DeleteBooking(booking.Id);
        await context.SaveChangesAsync();

        Booking? result = await context.Bookings.FindAsync(booking.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteBooking_DoesNothingWhenBookingDoesNotExist()
    {
        using CinemaGoDbContext context = CreateContext();
        BookingRepository repository = new BookingRepository(context);

        await repository.DeleteBooking(999);
        await context.SaveChangesAsync();

        Assert.Empty(await context.Bookings.ToListAsync());
    }
}
