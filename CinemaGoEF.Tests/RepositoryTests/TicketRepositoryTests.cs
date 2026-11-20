using CinemaGoEF.Core.Models.Entities;
using CinemaGoEF.Infrastructure.Data;
using CinemaGoEF.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Assert = Xunit.Assert;

namespace CinemaGoEF.Tests.RepositoryTests;

public class TicketRepositoryTests
{
    private CinemaGoDbContext CreateContext()
    {
        DbContextOptions<CinemaGoDbContext> options = new DbContextOptionsBuilder<CinemaGoDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new CinemaGoDbContext(options);
    }

    private StandardTicket CreateTicket()
    {
        return new StandardTicket
        {
            BookingId = 1,
            SeatId = 1,
            TicketCode = "TICKET001",
            Price = 15,
            IsRefunded = false
        };
    }

    [Fact]
    public async Task GetAll_ReturnsAllTickets()
    {
        using CinemaGoDbContext context = CreateContext();
        TicketRepository repository = new TicketRepository(context);

        context.Set<Ticket>().Add(CreateTicket());

        context.Set<Ticket>().Add(new VipTicket
        {
            BookingId = 2,
            SeatId = 2,
            TicketCode = "TICKET002",
            Price = 30,
            IsRefunded = false
        });

        await context.SaveChangesAsync();

        ICollection<Ticket> tickets = await repository.GetAll();

        Assert.Equal(2, tickets.Count);
    }

    [Fact]
    public async Task GetById_ReturnsCorrectTicket()
    {
        using CinemaGoDbContext context = CreateContext();

        StandardTicket ticket = CreateTicket();
        context.Set<Ticket>().Add(ticket);
        await context.SaveChangesAsync();

        TicketRepository repository = new TicketRepository(context);

        Ticket? result = await repository.GetById(ticket.Id);

        Assert.NotNull(result);
        Assert.Equal(ticket.TicketCode, result.TicketCode);
        Assert.Equal(ticket.Price, result.Price);
    }

    [Fact]
    public async Task GetById_ReturnsNullWhenTicketDoesNotExist()
    {
        using CinemaGoDbContext context = CreateContext();
        TicketRepository repository = new TicketRepository(context);

        Ticket? result = await repository.GetById(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task Add_AddsTicketToDatabase()
    {
        using CinemaGoDbContext context = CreateContext();
        TicketRepository repository = new TicketRepository(context);

        StandardTicket ticket = CreateTicket();

        await repository.Add(ticket);
        await context.SaveChangesAsync();

        Ticket? result = await context.Set<Ticket>().FindAsync(ticket.Id);

        Assert.NotNull(result);
        Assert.Equal(ticket.TicketCode, result.TicketCode);
        Assert.Equal(ticket.Price, result.Price);
    }

    [Fact]
    public async Task Update_UpdatesTicketData()
    {
        using CinemaGoDbContext context = CreateContext();

        StandardTicket ticket = CreateTicket();
        context.Set<Ticket>().Add(ticket);
        await context.SaveChangesAsync();

        TicketRepository repository = new TicketRepository(context);

        ticket.Price = 25;
        ticket.TicketCode = "UPDATED001";

        await repository.Update(ticket);
        await context.SaveChangesAsync();

        Ticket? result = await context.Set<Ticket>().FindAsync(ticket.Id);

        Assert.NotNull(result);
        Assert.Equal(25, result.Price);
        Assert.Equal("UPDATED001", result.TicketCode);
    }

    [Fact]
    public async Task Delete_DeletesExistingTicket()
    {
        using CinemaGoDbContext context = CreateContext();

        StandardTicket ticket = CreateTicket();
        context.Set<Ticket>().Add(ticket);
        await context.SaveChangesAsync();

        TicketRepository repository = new TicketRepository(context);

        await repository.Delete(ticket.Id);
        await context.SaveChangesAsync();

        Ticket? result = await context.Set<Ticket>().FindAsync(ticket.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task Delete_DoesNothingWhenTicketDoesNotExist()
    {
        using CinemaGoDbContext context = CreateContext();
        TicketRepository repository = new TicketRepository(context);

        await repository.Delete(999);
        await context.SaveChangesAsync();

        Assert.Empty(await context.Set<Ticket>().ToListAsync());
    }
}
